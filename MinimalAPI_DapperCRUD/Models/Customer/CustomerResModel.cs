namespace MinimalAPI_DapperCRUD.Models.Customer
{
    public class CustomerResModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool DeleteFlag { get; set; }
    }
}
