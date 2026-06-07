using AutoMapper;
using BL_Interfaces;
using DAL_interfaces;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yedidim_3DAL;
using YZ_Entities;

namespace Yedidim_2BL
{
    public class CallBL: ICallBl
    {
        private readonly IcallDal _callDal;
        private readonly IMapper _mapper;
        public CallBL(IcallDal callDal, IMapper mapper)
        {
            _callDal = callDal;
            _mapper = mapper;
        }
        public void AddCall(CallDTO call)
        {
          _callDal.InsertCall(_mapper.Map<Call>(call));
           
        }

        public void AddCall(Call call)
        {
            _callDal.InsertCall(call);
        }

        public List<CallDTO> GetAllCals()
        {
           var vlDTOs= _mapper.Map <List<CallDTO>>(_callDal.GetAllCallswithouVolunteer());
            return vlDTOs;
        }
            
        public List<string> GetCallsByCategory(CategoryDTO c) { 
        return _callDal.GetCallsByCategory(c.IdCategory).Select(call => call.Description).ToList();
        }
        public bool UpdateCall(int idVolunteer, int idcall)
        {
           return  _callDal.UpdateCall(idVolunteer, idcall);
        }

       
















        //private readonly DataRepository _repo = new DataRepository(); // מחלקת DAL
        //private readonly GeocodingService _geo = new GeocodingService(); // שירות גיאוקודינג

        //// פונקציה לבדיקת תקינות זמן יעד
        //private void ValidateTargetTime(DateTime openTime, DateTime? targetTime)
        //{
        //    if (targetTime != null && targetTime <= openTime)
        //    {
        //        throw new ArgumentException("TargetTime must be after OpenTime.");
        //        // ❗ שגיאה אם זמן היעד מוקדם מזמן הפתיחה
        //    }
        //}

        //// הוספת קריאה חדשה
        //public async Task<bool> AddCall(Call call)
        //{
        //    // 1) בדיקת תקינות זמן יעד
        //    ValidateTargetTime(call.DateCreated, call.TargeTime);

        //    // 2) המרת כתובת לקואורדינטות
        //    var result = await _geo.GetCoordinatesAsync(call.AdressCall);
        //    if (!result.IsValid)
        //        return false; // הכתובת לא קיימת

        //    call.Latitude = result.lat;
        //    call.Longitude = result.lon;

        //    // 3) שמירה ב־DAL
        //    _repo.AddCall(call);

        //    return true; // אם כל הפעולות עברו בהצלחה
        //}
    }
}
