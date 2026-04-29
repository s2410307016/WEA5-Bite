//using System.Data.Common;
//using BITE.Core.Entities;
//using BITE.Core.Interfaces;

//namespace BITE.Infrastructure;

//public class RestaurantRepository : IRestaurantRepository
//{
//    private readonly IDbConnectionFactory _factory;

//    public RestaurantRepository(IDbConnectionFactory factory)
//    {
//        _factory = factory;
//    }

//    public async Task<Restaurant?> GetByIdAsync(int id)
//    {
//        await using var conn = _factory.CreateConnection();
//        await conn.OpenAsync();

//        await using var cmd = conn.CreateCommand();
//        cmd.CommandText = "SELECT Id, Name, Description FROM Restaurants WHERE Id = @id";

//        var p = cmd.CreateParameter();
//        p.ParameterName = "@id";
//        p.Value = id;
//        cmd.Parameters.Add(p);

//        await using var reader = await cmd.ExecuteReaderAsync();

//        if (!await reader.ReadAsync())
//            return null;

//        return new Restaurant
//        {
//            Id = reader.GetInt32(0),
//            Name = reader.GetString(1)
//        };
//    }
//}