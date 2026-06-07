using AutoMapper;
using BL_Interfaces;
using DAL_interfaces;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Yedidim_3DAL;
using YZ_Entities;
//using DALByADO_SQL_DB;
namespace Yedidim_2BL
{
    public class VolunteerBL: IVolunteerBL
    {
        private readonly DataRepository _repo=new DataRepository();
        private readonly GeocodingService _geo =new GeocodingService();
        private IVolunteerDal _IVolunteerDal;
        private readonly IMapper _mapper;
        public VolunteerBL(IVolunteerDal volunteerDal, IMapper mapper)
        {
            this._IVolunteerDal=volunteerDal;
            this._mapper=mapper;
        }
        //בדיקת תקינות מספר טלפון
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            return !string.IsNullOrEmpty(phoneNumber)
                   && phoneNumber.Length == 10
                   && phoneNumber.StartsWith("0")
                   && phoneNumber.All(char.IsDigit);
        }
        //בדיקת תקינות כתובת מייל
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // דוגמה רג'קס בסיסי + בדיקה פשוטה
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }


        //הוספת מתנדב חדש
        public async Task< bool> AddVolunteer(VolunteerDTO vol)
        {
            //(1)בדיקה שהכתובת קיימת
            var result = await _geo.GetCoordinatesAsync(vol.Adress);
            if(!result.IsValid) return false;//הכתובת לא קיימת
            // 2) עדכון קואורדינטות
            vol.Latitude = result.lat;
            vol.Longitude = result.lon;
            // 3) בדיקות תקינות טלפון ואימייל
            if (!IsValidPhoneNumber(vol.PhoneNumber))
                throw new ArgumentException("Invalid phone number. Must be 10 digits and start with 0.");
            
            if (!IsValidEmail(vol.Email))
                throw new ArgumentException("Invalid email format.");
            // 4) שמירה ב־DAL
            //_repo.AddVolunteer(vol);
            Volunteer vEnt= _mapper.Map<Volunteer >(vol);   
            return _IVolunteerDal.AddVolunteer(vEnt);
          // return true;
        }
        // החזרת כל המתנדבים
    public List<VolunteerDTO> GetAllVolunteers()
        {
            var vlDTOs = _mapper.Map<List<VolunteerDTO>>(_repo.GetVolunteers());
            return vlDTOs;

            
        }
        public VolunteerDTO Authenticate(VolunteerDTO v)
        {
            //VolunteerDAL dal = new VolunteerDAL();
            Volunteer vEnt = _mapper.Map<Volunteer>(v);
            var retValue= _IVolunteerDal.Authenticate(vEnt);
            return _mapper.Map<VolunteerDTO >(retValue);
        }
    }
}
