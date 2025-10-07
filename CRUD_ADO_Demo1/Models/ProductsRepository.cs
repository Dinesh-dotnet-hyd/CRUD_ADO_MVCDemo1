using Microsoft.AspNetCore.Mvc.Formatters;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;

namespace CRUD_ADO_Demo1.Models
{
    public class ProductsRepository
    {
        private readonly string connString;
        
        public ProductsRepository(IConfiguration configuration)
        {
            connString = configuration.GetConnectionString("DefaultConnection");
        }
        public IEnumerable<Products> GetAll()
        {
            var list  = new List<Products>();
            using var conn = new SqlConnection(connString) ;
            using var cmd = new SqlCommand("Select * from Products",conn);
            conn.Open();
            var reader =  cmd.ExecuteReader();
            while(reader.Read())
            {
                list.Add(new Products { Id = reader.GetInt32(0), Name=reader.GetString(1),price=reader.GetDecimal(2)});
            }
            return list;
        }
        public Products GetById(int id)
        {
            using var conn = new SqlConnection(connString);
            using var cmd = new SqlCommand("Select * from Products where Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Products { Id = reader.GetInt32(0),Name=reader.GetString(1), price=reader.GetDecimal(2)};
            }
            return null;
        }
        public void Create(Products products) { 
            using var conn = new SqlConnection(connString);
            try
            {
                using var cmd = new SqlCommand("insert into Products(Id, Name, price) Values(@id, @name, @price)", conn);
                cmd.Parameters.AddWithValue("@id", products.Id);
                cmd.Parameters.AddWithValue("@name", products.Name);
                cmd.Parameters.AddWithValue("@price", products.price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public void Update(Products products)
        {
            string query = "Update Products set Name=@name, price=@price where Id=@id";
            using var conn = new SqlConnection(connString);
            try
            {
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", products.Name);
                cmd.Parameters.AddWithValue("@price", products.price);
                cmd.Parameters.AddWithValue("@id", products.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close ();
            } 
        }
        public void Delete(int id)
        {
            string query = "Delete from Products where id= @id";
            using var conn = new SqlConnection(connString);
            using var cmd = new SqlCommand (query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        } 
    }
}
