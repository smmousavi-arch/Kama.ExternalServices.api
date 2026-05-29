using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.GetList;

internal static class ShebaInquiryItemValidator
{
    public static List<string> Validate(ShebaInquiryItemRequest item)
    {
        List<string> errors = [];

        // Validate AccountOwnerType
        if (!Enum.IsDefined(item.AccountOwnerType))
        {
            errors.Add("��� ���� ���� ����� �?��");
        }

        // Validate NationalId for RealPerson
        if (item.AccountOwnerType == AccountOwnerType.RealPerson)
        {
            if (string.IsNullOrEmpty(item.NationalId))
            {
                errors.Add("�� ��? �� ���� ��?�");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(item.NationalId, @"^\d{10}$"))
            {
                errors.Add("�� ��? ��?� 10 ���? ����");
            }
        }

        // Validate LegalId for LegalPerson
        if (item.AccountOwnerType == AccountOwnerType.LegalPerson)
        {
            if (string.IsNullOrEmpty(item.LegalId))
            {
                errors.Add("����� ����? �� ���� ��?�");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(item.LegalId, @"^\d{11}$"))
            {
                errors.Add("����� ����? ��?� 11 ���? ����");
            }
        }

        // Validate ShebaId
        if (string.IsNullOrEmpty(item.ShebaId))
        {
            errors.Add("����� ��� �� ���� ��?�");
        }
        else if (!System.Text.RegularExpressions.Regex.IsMatch(item.ShebaId, @"^IR\d{24}$"))
        {
            errors.Add("���� ����� ��� ��?� �?��");
        }

        return errors;
    }
}
