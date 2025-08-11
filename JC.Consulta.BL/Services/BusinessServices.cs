using JC.Consulta.BL.Interface;
using JC.Consulta.DAL.Interfaces;
using JC.Consulta.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Consulta.BL.Services
{
    public class BusinessServices : IBusinessServices
    {
        private readonly IParticipantesService _participantesService;
        public BusinessServices(IParticipantesService participantesService)
        {
            _participantesService = participantesService;
        }

        public async Task AddParticipanteAsync(Participantes participante)
        {
            await _participantesService.AddParticipanteAsync(participante);
        }

        public async Task<List<Participantes>> GetallAsync()
        {
            var lista = await _participantesService.GetParticipantesAsync();
            return lista;
        }
    }
}
