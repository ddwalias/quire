using System;
using System.Globalization;

namespace Quire;

internal partial class CMathcadPrimeWorksheetReadonlyOptions
{
    private bool _fileLocationHistoryDisabled;
    private global::Quire.Automation.WorksheetOperations _operationsWithEnabledStateGeneration;
    private bool _requestToUpdateInputsEnabled;
    private bool _caseInsensitiveAliasComparisonEnabled;

    public int SetOptionValue(global::Quire.Automation.WorksheetReadonlyOptionNames optionNameArg, object optionValueArg)
    {
        try
        {
            // One shared status exit: Release IL keeps a single status local and returns it.
            int status;
            switch (optionNameArg)
            {
                case global::Quire.Automation.WorksheetReadonlyOptionNames.FileLocationHistoryDisabled:
                {
                    bool disabled = false;
                    if (TryConvertToBool(optionValueArg, ref disabled))
                    {
                        _fileLocationHistoryDisabled = disabled;
                        status = 0;
                    }
                    else
                    {
                        status = 1;
                    }

                    break;
                }
                case global::Quire.Automation.WorksheetReadonlyOptionNames.OperationsWithEnabledStateGeneration:
                {
                    if (Enum.TryParse<global::Quire.Automation.WorksheetOperations>(optionValueArg.ToString(), out var operations))
                    {
                        _operationsWithEnabledStateGeneration = operations;
                        status = 0;
                    }
                    else
                    {
                        status = 1;
                    }

                    break;
                }
                case global::Quire.Automation.WorksheetReadonlyOptionNames.RequestToUpdateInputsEnabled:
                {
                    bool enabled = false;
                    if (TryConvertToBool(optionValueArg, ref enabled))
                    {
                        _requestToUpdateInputsEnabled = enabled;
                        status = 0;
                    }
                    else
                    {
                        status = 1;
                    }

                    break;
                }
                case global::Quire.Automation.WorksheetReadonlyOptionNames.CaseInsensitiveAliasComparisonEnabled:
                {
                    bool enabled = false;
                    if (TryConvertToBool(optionValueArg, ref enabled))
                    {
                        _caseInsensitiveAliasComparisonEnabled = enabled;
                        status = 0;
                    }
                    else
                    {
                        status = 1;
                    }

                    break;
                }
                default:
                    status = 1;
                    break;
            }

            return status;
        }
        catch
        {
        }

        return 1;
    }

    private static bool TryConvertToBool(object value, ref bool returnValue)
    {
        if (value != null)
        {
            if (value is bool)
            {
                returnValue = (bool)value;
                return true;
            }

            if (value is short || value is int || value is long)
            {
                returnValue = Convert.ToInt32(value) != 0;
                return true;
            }
        }

        return false;
    }
    public global::Quire.Controls.Core.DocumentReadonlyOptions ConvertToDocumentReadonlyOptions()
    {
        return new global::Quire.Controls.Core.DocumentReadonlyOptions(
            _operationsWithEnabledStateGeneration.HasFlag(global::Quire.Automation.WorksheetOperations.Save),
            !_fileLocationHistoryDisabled,
            _requestToUpdateInputsEnabled,
            _caseInsensitiveAliasComparisonEnabled);
    }
    public CMathcadPrimeWorksheetReadonlyOptions() { }
}
