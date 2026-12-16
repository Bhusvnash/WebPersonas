using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WedPersonas.Models
{
		public class PersonaModel
		{
				public long? Id { get; set; }
				public string? Nombre { get; set; }
				public string? Telefono { get; set; }

				// Constructor publico vacio para facilitar la creacion de instancias
				public PersonaModel() { }

				private PersonaModel(long? id, string? nombre, string? telefono)
				{
						this.Id = id;
						this.Nombre = nombre;
						this.Telefono = telefono;
				}

				private static string _connectionString = string.Empty;

				private static string StrCnn =>
						string.IsNullOrWhiteSpace(_connectionString)
								? throw new InvalidOperationException("La cadena de conexion no ha sido configurada. Llama a PersonaModel.Configure(...) al iniciar.")
								: _connectionString;

				// Configura la cadena de conexion desde Program.cs
				public static void Configure(string connectionString)
				{
						if (string.IsNullOrWhiteSpace(connectionString))
								throw new ArgumentException("La cadena de conexion no puede estar vacia.", nameof(connectionString));

						_connectionString = connectionString;
				}

				public static async Task<List<PersonaModel>> GetAllAsync()
				{
						var personas = new List<PersonaModel>();
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										await cnn.OpenAsync();
										var sql = "SELECT * FROM personas";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												using (var r = await cmd.ExecuteReaderAsync())
												{
														while (await r.ReadAsync())
														{
																personas.Add(new PersonaModel(
																		r.GetInt64(r.GetOrdinal("id")),
																		r.IsDBNull(r.GetOrdinal("nombre")) ? null : r.GetString(r.GetOrdinal("nombre")),
																		r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString(r.GetOrdinal("telefono"))
																));
														}
												}
										}
								}
								return personas;
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static async Task<PersonaModel?> GetByIdAsync(long id)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										await cnn.OpenAsync();
										var sql = "SELECT * FROM personas WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", id);
												using (var r = await cmd.ExecuteReaderAsync())
												{
														if (await r.ReadAsync())
														{
																return new PersonaModel(
																		r.GetInt64(r.GetOrdinal("id")),
																		r.IsDBNull(r.GetOrdinal("nombre")) ? null : r.GetString(r.GetOrdinal("nombre")),
																		r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString(r.GetOrdinal("telefono"))
																);
														}
												}
										}
								}
								return null;
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static async Task<bool> NewPersonaAsync(PersonaModel persona)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										await cnn.OpenAsync();
										var sql = "INSERT INTO personas (nombre, telefono) VALUES (@nombre, @telefono)";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@nombre", (object?)persona.Nombre ?? DBNull.Value);
												cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);

												int filasAfectadas = await cmd.ExecuteNonQueryAsync();
												return filasAfectadas > 0;
										}
								}
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static async Task<bool> UpdateAsync(PersonaModel persona)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										await cnn.OpenAsync();
										var sql = "UPDATE personas SET nombre = @nombre, telefono = @telefono WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", persona.Id ?? (object)DBNull.Value);
												cmd.Parameters.AddWithValue("@nombre", (object?)persona.Nombre ?? DBNull.Value);
												cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);

												int filasAfectadas = await cmd.ExecuteNonQueryAsync();
												return filasAfectadas > 0;
										}
								}
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static async Task<bool> DeleteAsync(long id)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										await cnn.OpenAsync();
										var sql = "DELETE FROM personas WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", id);

												int filasAfectadas = await cmd.ExecuteNonQueryAsync();
												return filasAfectadas > 0;
										}
								} 
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static List<PersonaModel> GetAll()
				{
						var personas = new List<PersonaModel>();
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										cnn.Open();
										var sql = "SELECT * FROM personas";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												using (var r = cmd.ExecuteReader())
												{
														while (r.Read())
														{
																personas.Add(new PersonaModel(
																		r.GetInt64(r.GetOrdinal("id")),
																		r.IsDBNull(r.GetOrdinal("nombre")) ? null : r.GetString(r.GetOrdinal("nombre")),
																		r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString(r.GetOrdinal("telefono"))
																));
														}
												}
										}
								}
								return personas;
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static PersonaModel? GetById(long id)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										cnn.Open();
										var sql = "SELECT * FROM personas WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", id);
												using (var r = cmd.ExecuteReader())
												{
														if (r.Read())
														{
																return new PersonaModel(
																		r.GetInt64(r.GetOrdinal("id")),
																		r.IsDBNull(r.GetOrdinal("nombre")) ? null : r.GetString(r.GetOrdinal("nombre")),
																		r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString(r.GetOrdinal("telefono"))
																);
														}
												}
										}
								}
								return null;
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static bool NewPersona(PersonaModel persona)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										cnn.Open();
										var sql = "INSERT INTO personas (nombre, telefono) VALUES (@nombre, @telefono)";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@nombre", (object?)persona.Nombre ?? DBNull.Value);
												cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);

												int filasAfectadas = cmd.ExecuteNonQuery();
												return filasAfectadas > 0;
										}
								}
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static bool Update(PersonaModel persona)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										cnn.Open();
										var sql = "UPDATE personas SET nombre = @nombre, telefono = @telefono WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", persona.Id ?? (object)DBNull.Value);
												cmd.Parameters.AddWithValue("@nombre", (object?)persona.Nombre ?? DBNull.Value);
												cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);

												int filasAfectadas = cmd.ExecuteNonQuery();
												return filasAfectadas > 0;
										}
								}
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}

				public static bool Delete(long id)
				{
						try
						{
								using (SqlConnection cnn = new SqlConnection(StrCnn))
								{
										cnn.Open();
										var sql = "DELETE FROM personas WHERE id = @id";
										using (var cmd = new SqlCommand(sql, cnn))
										{
												cmd.Parameters.AddWithValue("@id", id);

												int filasAfectadas = cmd.ExecuteNonQuery();
												return filasAfectadas > 0;
										}
								} 
						}
						catch (Exception e)
						{
								throw new Exception(e.Message);
						}
				}
				
		}
}
