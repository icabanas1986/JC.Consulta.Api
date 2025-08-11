using JC.Consulta.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Consulta.BL.Interface
{
    public interface IBusinessServices
    {
        Task AddParticipanteAsync(Participantes participante);

        Task<List<Participantes>> GetallAsync();
    }
}
