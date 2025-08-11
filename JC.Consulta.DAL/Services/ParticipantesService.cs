using JC.Consulta.DAL.Interfaces;
using JC.Consulta.DAL.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Consulta.DAL.Services
{
    public class ParticipantesService: IParticipantesService
    {
        private readonly SqlConnection _conn;
        public ParticipantesService(SqlConnection conn)
        {
            _conn = conn;
        }

        public async Task<List<Participantes>> GetParticipantesAsync()
        {
            var participantes = new List<Participantes>();
            try
            {
                await _conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT Cedula, Contacto,Titulo,Correo,Telefono,Company " +
                    "FROM Participantes", _conn))
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Participantes p = new Participantes()
                            {
                                Cedula = reader.GetString(0),
                                Nombre = reader.GetString(1),
                                Titulo = reader.GetString(2),
                                Correo = reader.GetString(3),
                                Telefono = reader.GetString(4),
                                Company = reader.GetString(5)
                            };
                            participantes.Add(p);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (log them, rethrow, etc.)
                throw new Exception("Error retrieving participantes", ex);
            }
            finally
            {
                await _conn.CloseAsync();
            }
            return participantes;
        }

        public async Task AddParticipanteAsync(Participantes participante)
        {
            try
            {
                await _conn.OpenAsync();
                using (var cmd = new SqlCommand("INSERT INTO Participantes (Cedula, Contacto,Titulo,Correo,Telefono,fechaRegistro,Company) " +
                    "VALUES (@cedula, @nombre, @titulo, @correo,@telefono,@fechaRegistro,@company)", _conn))
                {
                    cmd.Parameters.AddWithValue("@cedula", participante.Cedula);
                    cmd.Parameters.AddWithValue("@nombre", participante.Nombre);
                    cmd.Parameters.AddWithValue("@titulo", participante.Titulo);
                    cmd.Parameters.AddWithValue("@correo", participante.Correo);
                    cmd.Parameters.AddWithValue("@telefono", participante.Telefono);
                    cmd.Parameters.AddWithValue("@fechaRegistro", DateTime.Now);
                    cmd.Parameters.AddWithValue("@company", participante.Company);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (log them, rethrow, etc.)
                throw new Exception("Error adding participante", ex);
            }
            finally
            {
                await _conn.CloseAsync();
            }
        }
    }
}
