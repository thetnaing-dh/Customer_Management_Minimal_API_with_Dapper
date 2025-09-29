namespace MinimalAPI_DapperCRUD.EndPoints.Customer
{
    public static class CustomerEndPoint
    {
        private static readonly string _connectionString = "Server=.;Database=CustomerDB;User Id=sa;Password=23032106;TrustServerCertificate=True;";
        static DapperService _service = new DapperService(_connectionString);

        public static void UseCustomerEndPoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/Customer",() => {
                string query = @"SELECT * FROM Tbl_Customer WHERE DeleteFlag = 0;";
                List<CustomerReqModel> models = _service.Query<CustomerReqModel>(query);
                if (models.Count == 0)
                {
                    return Results.BadRequest("No Customer Found.");
                }
                else
                {
                    return Results.Ok(models);
                }
            })
            .WithName("GetCustomer")
            .WithOpenApi();

            app.MapPost("/Customer", (CustomerReqModel customerReqModel) => {
                string query = @"INSERT INTO Tbl_Customer (Name, Phone, Address) 
                                VALUES(@Name, @Phone, @Address);";
                var paramater = new CustomerReqModel {
                    Name = customerReqModel.Name,
                    Phone = customerReqModel.Phone,
                    Address = customerReqModel.Address
                };
                var result = _service.Execute(query, paramater);

                if (result > 0)
                {
                    return Results.Ok("Inserting Successfully.");
                }
                else
                {
                    return Results.BadRequest("Inserting Failed.");
                }
            })
            .WithName("InsertCustomer")
            .WithOpenApi();

            app.MapPut("/Customer/{id}", (int id, CustomerReqModel customerReqModel) => {

                string checkQuery = @"SELECT * FROM Tbl_Customer WHERE DeleteFlag = 0 AND Id = @Id;";

                var checkResult = _service.QueryFirstOrDefault<CustomerReqModel>(checkQuery,new {Id = id});

                if (checkResult == null)
                {
                    return Results.BadRequest("No Customer Found or Deleted.");
                }

                string query = @"UPDATE Tbl_Customer SET 
                                Name = @Name 
                                , Phone = @Phone
                                , Address = @Address 
                                WHERE Id = @Id;";
                var paramater = new CustomerResModel
                {
                    Id = id,
                    Name = customerReqModel.Name,
                    Phone = customerReqModel.Phone,
                    Address = customerReqModel.Address
                };
                var result = _service.Execute(query, paramater);

                if (result > 0)
                {
                    return Results.Ok("Updating Successfully.");
                }
                else
                {
                    return Results.BadRequest("Updating Failed.");
                }
            })
            .WithName("UpdateCustomer")
            .WithOpenApi();

            app.MapDelete("/Customer/{id}", (int id) => {
                string checkQuery = @"SELECT * FROM Tbl_Customer WHERE DeleteFlag = 0 AND Id = @Id;";

                var checkResult = _service.QueryFirstOrDefault<CustomerReqModel>(checkQuery, new { Id = id });

                if (checkResult == null)
                {
                    return Results.BadRequest("No Customer Found or Deleted.");
                }

                string query = @"UPDATE Tbl_Customer SET 
                                DeleteFlag = 1 
                                WHERE Id = @Id;";
               
                var result = _service.Execute(query,new { Id = id });

                if (result > 0)
                {
                    return Results.Ok("Deleting Successfully.");
                }
                else
                {
                    return Results.BadRequest("Deleting Failed.");
                }
            })
            .WithName("DeleteCustomer")
            .WithOpenApi();
        }
    }
}
