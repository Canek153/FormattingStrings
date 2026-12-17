namespace FormattingStrings;

public static class Interpolation
{
    public static string GetDepositCsv(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        // TODO #4-1. Analyze the method unit tests and implement the method.
        FormattableString csv = $@"{id},""{name}"",{balance:F2},""{interestRate:P2}"",""{deposit:C4}"",{iban}";
        return FormattableString.Invariant(csv);

    }

    public static string GetProductCsv(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock, int unitsOnOrder, int reorderLevel, bool discontinued)
    {
        // TODO #4-2. Analyze the method unit tests and implement the method.
        FormattableString csv = $@"{id},""{name}"",{supplierId},{categoryId},""{quantityPerUnit}"",{unitPrice:F2},{unitInStock},{unitsOnOrder},{reorderLevel},{(discontinued ? 0 : 1)}";
        return FormattableString.Invariant(csv);

    }

    public static string GetDepositJson(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        // TODO #4-3. Analyze the method unit tests and implement the method.
        FormattableString json = $@"{{ ""id"": {id}, ""name"": ""{name}"", ""balance"": {balance:F2}, ""rate"": {interestRate:F2}, ""deposit"": {deposit:F4}, ""account"": ""{iban}"" }}";
        return FormattableString.Invariant(json);

    }

    public static string GetProductXml(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock, int unitsOnOrder, int reorderLevel, bool discontinued)
    {
        // TODO #4-4. Analyze the method unit tests and implement the method.
        FormattableString xml = $@"<product id=""{id}"" name=""{name}"" category=""{categoryId}"" available=""{(discontinued ? "Yes" : "No")}""><supplier>{supplierId}</supplier><quantity>{quantityPerUnit}</quantity><price>{unitPrice:F4}</price><stock>{unitInStock}</stock><ordered>{unitsOnOrder}</ordered><reorder>{reorderLevel}</reorder></product>";
        return FormattableString.Invariant(xml);

    }

    public static string GetDepositTable(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        // TODO #4-5. Analyze the method unit tests and implement the method.
        FormattableString table = $"| {id,5} | {name,-20} | {balance,-24:C4} | {interestRate,4:P0} | {deposit,-15:N2} | {iban,-25} |";
        return FormattableString.Invariant(table);


    }

    public static string GetProductList(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock)
    {
        // TODO #4-6. Analyze the method unit tests and implement the method.
        FormattableString list = $"{id,-4} {name,-26} {categoryId,1} {unitPrice,-8:C2} {unitInStock,2} {quantityPerUnit,-20}";
        return FormattableString.Invariant(list);
    }
}
