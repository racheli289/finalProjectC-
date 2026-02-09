using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;

namespace DAL_interfaces
{
    public interface IVolunteerDal
    {
        public bool AddVolunteer(Volunteer v);
        public bool DeleteVolanteer(string identityNumber);
        public Volunteer GetVolunteerByID(int volunteerID);
        public Volunteer Authenticate(Volunteer v);

    }
}
