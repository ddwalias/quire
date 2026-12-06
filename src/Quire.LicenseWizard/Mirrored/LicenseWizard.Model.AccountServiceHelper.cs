#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Security.Cryptography;
using Quire.LicenseWizard.Ptc.Account;

namespace Quire.LicenseWizard.Model;

public partial class AccountServiceHelper
{
    private PtcAccountServiceClient _accountServiceClient;

    private const string TagsPattern = "<[^>]+>";

    private static readonly string seed = "PTC External Webservice";

    private static readonly string requestorId = "c69fd823444fd913dd44fb842b7f7795";

    public AccountServiceHelper(ResourceDictionary resources)
        : this(null, resources)
    {
    }

    public AccountServiceHelper(string url, ResourceDictionary resources)
    {
        Resources = resources;
        if (url != null)
        {
            BasicHttpBinding binding = new BasicHttpBinding();
            EndpointAddress remoteAddress = new EndpointAddress(url);
            _accountServiceClient = new PtcAccountServiceClient(binding, remoteAddress);
        }
        else
        {
            _accountServiceClient = new PtcAccountServiceClient(PtcAccountServiceClient.EndpointConfiguration.PtcAccountServicePort);
        }
    }

    private ResourceDictionary Resources { get; set; }

    public bool VerifyAccount(string username, SecureString password)
    {
        string pw = ConvertToUnsecureString(password);
        return _accountServiceClient.isPasswordAsync(username, pw).Result.@return;
    }

    public void CreateAccount(AccountInfo accountInfo)
    {
        DateTime now = DateTime.Now.ToUniversalTime();
        createAccount createAccountMessage = new createAccount();
        createAccountMessage.accountRequest = new ptcAccountRequest();
        createAccountMessage.accountRequest.requestMd5 = GetRequestMD5Token(requestorId, now);
        createAccountMessage.accountRequest.requestorId = requestorId;
        createAccountMessage.accountRequest.requestTimestamp = now.ToString("R");
        createAccountMessage.accountRequest.attributeValues = new ptcAccountRequestEntry[13 + (accountInfo.IsStudent ? 1 : 0)];
        createAccountMessage.accountRequest.attributeValues[0] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[0].key = "givenname";
        createAccountMessage.accountRequest.attributeValues[0].value = accountInfo.FirstName;
        createAccountMessage.accountRequest.attributeValues[1] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[1].key = "sn";
        createAccountMessage.accountRequest.attributeValues[1].value = accountInfo.LastName;
        createAccountMessage.accountRequest.attributeValues[2] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[2].key = "mail";
        createAccountMessage.accountRequest.attributeValues[2].value = accountInfo.EMail;
        createAccountMessage.accountRequest.attributeValues[3] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[3].key = "userpassword";
        createAccountMessage.accountRequest.attributeValues[3].value = ConvertToUnsecureString(accountInfo.Password);
        createAccountMessage.accountRequest.attributeValues[4] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[4].key = "title";
        createAccountMessage.accountRequest.attributeValues[4].value = accountInfo.Title;
        createAccountMessage.accountRequest.attributeValues[5] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[5].key = "ptccustomername";
        createAccountMessage.accountRequest.attributeValues[5].value = accountInfo.Company;
        createAccountMessage.accountRequest.attributeValues[6] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[6].key = "postaladdress";
        createAccountMessage.accountRequest.attributeValues[6].value = accountInfo.Address;
        createAccountMessage.accountRequest.attributeValues[7] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[7].key = "ptccity";
        createAccountMessage.accountRequest.attributeValues[7].value = accountInfo.City;
        createAccountMessage.accountRequest.attributeValues[8] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[8].key = "st";
        createAccountMessage.accountRequest.attributeValues[8].value = accountInfo.State;
        createAccountMessage.accountRequest.attributeValues[9] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[9].key = "postalcode";
        createAccountMessage.accountRequest.attributeValues[9].value = accountInfo.ZipCode;
        createAccountMessage.accountRequest.attributeValues[10] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[10].key = "c";
        createAccountMessage.accountRequest.attributeValues[10].value = accountInfo.Country;
        createAccountMessage.accountRequest.attributeValues[11] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[11].key = "telephonenumber";
        createAccountMessage.accountRequest.attributeValues[11].value = accountInfo.Phone;
        createAccountMessage.accountRequest.attributeValues[12] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[12].key = "preferredlanguage";
        createAccountMessage.accountRequest.attributeValues[12].value = GetPreferredLanguage();
        if (accountInfo.IsStudent)
        {
            createAccountMessage.accountRequest.attributeValues[13] = new ptcAccountRequestEntry();
            createAccountMessage.accountRequest.attributeValues[13].key = "ptcgroups~ptcstudent";
            createAccountMessage.accountRequest.attributeValues[13].value = "Y";
        }

        createAccountResponse result = _accountServiceClient.createAccountAsync(createAccountMessage.accountRequest).Result;
        int returnCode = result.@return.returnCode;
        string returnMsg = result.@return.returnMsg;
        switch (returnCode)
        {
            case 0:
                return;
            case 1:
                throw new LicenseServiceException(RemoveTags(returnMsg));
            case 2:
                throw new LicenseServiceException(Resources["error.account.exists"] as string);
            default:
                throw new LicenseServiceException(RemoveTags(returnMsg));
        }
    }

    public void CreateAccount(string firstName, string lastName, string email, SecureString password)
    {
        DateTime now = DateTime.Now.ToUniversalTime();
        createAccount createAccountMessage = new createAccount();
        createAccountMessage.accountRequest = new ptcAccountRequest();
        createAccountMessage.accountRequest.requestMd5 = GetRequestMD5Token(requestorId, now);
        createAccountMessage.accountRequest.requestorId = requestorId;
        createAccountMessage.accountRequest.requestTimestamp = now.ToString("R");
        createAccountMessage.accountRequest.attributeValues = new ptcAccountRequestEntry[4];
        createAccountMessage.accountRequest.attributeValues[0] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[0].key = "givenname";
        createAccountMessage.accountRequest.attributeValues[0].value = firstName;
        createAccountMessage.accountRequest.attributeValues[1] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[1].key = "sn";
        createAccountMessage.accountRequest.attributeValues[1].value = lastName;
        createAccountMessage.accountRequest.attributeValues[2] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[2].key = "mail";
        createAccountMessage.accountRequest.attributeValues[2].value = email;
        createAccountMessage.accountRequest.attributeValues[3] = new ptcAccountRequestEntry();
        createAccountMessage.accountRequest.attributeValues[3].key = "userpassword";
        createAccountMessage.accountRequest.attributeValues[3].value = ConvertToUnsecureString(password);
        createAccountResponse result = _accountServiceClient.createAccountAsync(createAccountMessage.accountRequest).Result;
        int returnCode = result.@return.returnCode;
        string returnMsg = result.@return.returnMsg;
        switch (returnCode)
        {
            case 0:
                return;
            case 1:
                throw new LicenseServiceException(Resources["error.account.exists"] as string);
            default:
                throw new LicenseServiceException(returnMsg);
        }
    }

    private static string RemoveTags(string resource)
    {
        return Regex.Replace(resource, "<[^>]+>", string.Empty);
    }

    internal static string GetPreferredLanguage()
    {
        string result = "en";
        List<string> list = new List<string>(new string[7] { "fr", "de", "it", "ja", "ko", "ru", "es" });
        string text = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLower();
        if (((ICollection<string>)list).Contains(text))
        {
            result = text;
        }
        else if (text == "zh")
        {
            string cultureName = CultureInfo.CurrentUICulture.Name.ToLower();
            if (cultureName == "zh-cn" || cultureName == "zh-tw")
            {
                result = cultureName;
            }
        }

        return result;
    }

    private static string ConvertToUnsecureString(SecureString securePassword)
    {
        if (securePassword == null)
        {
            throw new ArgumentNullException("securePassword");
        }

        nint unmanagedString = IntPtr.Zero;
        try
        {
            unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(securePassword);
            return Marshal.PtrToStringUni(unmanagedString);
        }
        finally
        {
            Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
        }
    }

    private string GetRequestMD5Token(string requestorId, DateTime now)
    {
        int day = now.Day;
        string hashInput = string.Format("{0}{1}{2:00}", seed, requestorId, day);
        byte[] hashBytes = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(hashInput));
        StringBuilder stringBuilder = new StringBuilder();
        byte[] hashCopy = hashBytes;
        foreach (byte b in hashCopy)
        {
            stringBuilder.Append(string.Format("{0:X2}", b));
        }

        return stringBuilder.ToString();
    }
}
