using System;
using DTO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BL_Interfaces
{
    public interface IVolunteerBL
    {
        public   Task<bool> AddVolunteer(VolunteerDTO vol);
        public List<VolunteerDTO> GetAllVolunteers();

        public VolunteerDTO Authenticate(VolunteerDTO v);

    }
}
