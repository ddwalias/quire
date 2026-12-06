#nullable disable
#pragma warning disable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Text;
using Quire.License;
using Quire.PtcLicensePlpf;

namespace Quire.LicenseWizard.Model;

public partial class NetworkInterfaces
{
    private static List<NetworkInterface> _networks;

    private static readonly ILicenseProvider _licenseProvider;

    private static IEnumerable<NetworkInterface> Interfaces => _networks ?? (_networks = new List<NetworkInterface>(NetworkInterface.GetAllNetworkInterfaces()));

    private static IEnumerable<NetworkInterface> EligibleInterfaces => Interfaces.Where(IsWireless).Union(Interfaces.Where(IsEthernet)).ToList();

    static NetworkInterfaces()
    {
        _licenseProvider = new LicenseImpl();
    }

    public static IList<string> GetHostIds()
    {
        return GetHostIds(GetMACs(), _licenseProvider.GetHostId());
    }

    public static bool IsValidHostId(string hostId)
    {
        if (hostId.IsNotEmpty())
        {
            return hostId != "00-00-00-00-00-00";
        }

        return false;
    }

    internal static IList<string> GetHostIds(IEnumerable<string> macIds, string ptcHostId)
    {
        if (!macIds.IsNotEmpty(out var list))
        {
            list = new List<string>();
        }

        if (IsValidHostId(ptcHostId))
        {
            int index = list.IndexOf(ptcHostId);
            if (index != 0)
            {
                if (index > 0)
                {
                    list.RemoveAt(index);
                }

                list.Insert(0, ptcHostId);
            }
        }

        return list;
    }

    private static IEnumerable<string> GetMACs2()
    {
        IList<string> macAddresses = new List<string>();
        foreach (NetworkInterface eligibleInterface in EligibleInterfaces)
        {
            string macAddress = FormatMACAddress(eligibleInterface.GetPhysicalAddress());
            if (!macAddresses.Contains(macAddress))
            {
                macAddresses.Add(macAddress);
            }
        }

        return macAddresses;
    }

    private static bool IsEthernet(NetworkInterface nic)
    {
        if (nic.GetPhysicalAddress().ToString().Length <= 0)
        {
            return false;
        }

        OperationalStatus operationalStatus = nic.OperationalStatus;
        if (operationalStatus == OperationalStatus.Down || (uint)(operationalStatus - 4) <= 2u)
        {
            return false;
        }

        switch (nic.NetworkInterfaceType)
        {
            case NetworkInterfaceType.Ethernet:
            case NetworkInterfaceType.Ethernet3Megabit:
            case NetworkInterfaceType.FastEthernetT:
            case NetworkInterfaceType.FastEthernetFx:
            case NetworkInterfaceType.GigabitEthernet:
                return true;
            default:
                return false;
        }
    }

    private static bool IsWireless(NetworkInterface nic)
    {
        if (nic.GetPhysicalAddress().ToString().Length <= 0)
        {
            return false;
        }

        if (nic.OperationalStatus == OperationalStatus.NotPresent)
        {
            return false;
        }

        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
        {
            return true;
        }

        return false;
    }

    private static string FormatMACAddress(PhysicalAddress address)
    {
        return FormatMACAddress(address.ToString());
    }

    private static string FormatMACAddress(string address)
    {
        StringBuilder stringBuilder = new StringBuilder(17);
        for (int i = 0; i < address.Length; i++)
        {
            if (i > 0 && i % 2 == 0)
            {
                stringBuilder.Append("-");
            }

            stringBuilder.Append(address[i]);
        }

        return stringBuilder.ToString();
    }
}
