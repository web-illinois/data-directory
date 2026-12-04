namespace uofi_itp_directory_external.DataWarehouse {

    public class DataWarehouseItem {
        public string AddressLine1 { get; set; } = "";
        public string AddressLine2 { get; set; } = "";
        public string Building { get; set; } = "";
        public string City => UseCampusTransfer ? "Champaign" : CityFromCampus;
        public string CityFromCampus { private get; set; } = "";
        public string FirstName { get; set; } = "";
        public bool IsValid => !string.IsNullOrWhiteSpace(FirstName) || !string.IsNullOrWhiteSpace(LastName);
        public string LastName { get; set; } = "";
        public string MailCode => UseCampusTransfer ? TransferMailCode(Street3) : "";
        public string Name => IsValid ? $"{FirstName} {LastName} ({(string.IsNullOrWhiteSpace(Title) ? "N/A" : Title)})" : "";
        public string NetId { get; set; } = "";
        public string Phone { get; set; } = "";
        public string PhoneAreaCode { get; set; } = "";
        public string PhoneFull => (!string.IsNullOrWhiteSpace(PhoneAreaCode) ? PhoneAreaCode + "-" : "") + (Phone?.Length == 7 ? Phone[0..3] + "-" + Phone[3..7] : Phone);
        public string State { get; set; } = "";
        public string Street1 { private get; set; } = "";
        public string Street2 { private get; set; } = "";
        public string Street3 { private get; set; } = "";
        public string Title { get; set; } = "";
        public string Uin { get; set; } = "";
        public string ZipCode => ZipFromCampus == "00001" ? "61820" : ZipFromCampus;
        public string ZipFromCampus { private get; set; } = "";
        private bool UseCampusTransfer => CityFromCampus.Equals("UIUC Campus Mail", StringComparison.OrdinalIgnoreCase);

        public void TransferUp() {
            if (UseCampusTransfer) {
                if (ContainsCity(Street2)) {
                    AddressLine1 = Street1;
                } else if (string.IsNullOrWhiteSpace(Street2)) {
                    AddressLine1 = Street1;
                } else {
                    Building = Street1;
                    AddressLine1 = Street2;
                }
            }
        }

        internal static bool ContainsMailCode(string address) => address.Contains("M/C", StringComparison.OrdinalIgnoreCase);

        internal static bool ContainsCity(string address) => address.Contains("Champaign", StringComparison.OrdinalIgnoreCase) || address.Contains("Urbana", StringComparison.OrdinalIgnoreCase);

        internal static string TransferMailCode(string address) => ContainsMailCode(address) ? "M/C " + address.Replace("M/C ", "").Replace("M/C", "").Trim() : "";
    }
}