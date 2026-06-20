using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Exceptions;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface ISMSProfileService
    {
        Task<IPagedList<SMSProfileDTO>> GetSMSProfiles(int page, int size, string query = null);
        Task<SMSProfileDTO> GetSMSProfileById(int smsProfileId);
        Task AddSMSProfile(SMSProfileDTO smsProfile);
        Task UpdateSMSProfile(int smsProfileId, SMSProfileDTO smsProfile);
        Task RemoveSMSProfile(int smsProfileId);
    }

    public class SMSProfileService : ISMSProfileService
    {
        private readonly IRepository<SMSProfile> _smsProfileRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceHelper _serviceHelper;

        public SMSProfileService(
            IRepository<SMSProfile> smsProfileRepo,
            IUnitOfWork unitOfWork,
            IServiceHelper serviceHelper)
        {
            _smsProfileRepo = smsProfileRepo;
            _unitOfWork = unitOfWork;
            _serviceHelper = serviceHelper;
        }

        public async Task AddSMSProfile(SMSProfileDTO smsProfileDto)
        {
            smsProfileDto.AppName = smsProfileDto.AppName.Trim();

            if (await _smsProfileRepo.ExistAsync(v => v.AppName == smsProfileDto.AppName))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.SMS_PROFILE_EXIST);
            }

            _smsProfileRepo.Insert(new SMSProfile
            {
                Id = smsProfileDto.Id,
                AppName = smsProfileDto.AppName,
                SMSMinQty = smsProfileDto.SMSMinQty,
                ConfirmEmail = smsProfileDto.ConfirmEmail,
                SmtpAddress = smsProfileDto.SmtpAddress,
                Port = smsProfileDto.Port,
                Username = smsProfileDto.Username,
                Password = smsProfileDto.Password,
                Profile = smsProfileDto.Profile,
                SMSUserName = smsProfileDto.SMSUserName,
                SMSPassword = smsProfileDto.SMSPassword,
                SMSsubUserName = smsProfileDto.SMSsubUserName,
                IsActive = smsProfileDto.IsActive
            });

            await _unitOfWork.SaveChangesAsync();

        }

        public async Task<SMSProfileDTO> GetSMSProfileById(int smsProfileId)
        {
            var smsProfile = await _smsProfileRepo.GetAsync(smsProfileId);

            if(smsProfile == null) {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.SMS_PROFILE_NOT_EXIST);
            }

            return new SMSProfileDTO
            {
                Id = smsProfile.Id,
                AppName = smsProfile.AppName,
                SMSMinQty = smsProfile.SMSMinQty,
                ConfirmEmail = smsProfile.ConfirmEmail,
                SmtpAddress = smsProfile.SmtpAddress,
                Port = smsProfile.Port,
                Username = smsProfile.Username,
                Password = smsProfile.Password,
                Profile = smsProfile.Profile,
                SMSUserName = smsProfile.SMSUserName,
                SMSPassword = smsProfile.SMSPassword,
                SMSsubUserName = smsProfile.SMSsubUserName,
                IsActive = smsProfile.IsActive
            };
        }

        public Task<IPagedList<SMSProfileDTO>> GetSMSProfiles(int page, int size, string query = null)
        {
            var smsProfiles = from smsProfile in _smsProfileRepo.GetAll()
                              orderby smsProfile.Id descending
                              where string.IsNullOrWhiteSpace(query) || smsProfile.AppName.Contains(query)
                              select new SMSProfileDTO
                              {
                                  Id = smsProfile.Id,
                                  AppName = smsProfile.AppName,
                                  SMSMinQty = smsProfile.SMSMinQty,
                                  ConfirmEmail = smsProfile.ConfirmEmail,
                                  SmtpAddress = smsProfile.SmtpAddress,
                                  Port = smsProfile.Port,
                                  Username = smsProfile.Username,
                                  Password = smsProfile.Password,
                                  Profile = smsProfile.Profile,
                                  SMSUserName = smsProfile.SMSUserName,
                                  SMSPassword = smsProfile.SMSPassword,
                                  SMSsubUserName = smsProfile.SMSsubUserName,
                                  IsActive = smsProfile.IsActive
                              };

            return smsProfiles.AsNoTracking().ToPagedListAsync(page, size);
        }

        public async Task RemoveSMSProfile(int smsProfileId)
        {
            var smsProfile = await _smsProfileRepo.GetAsync(smsProfileId);

            if (smsProfile == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.SMS_PROFILE_NOT_EXIST);
            }

            _smsProfileRepo.Delete(smsProfile);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateSMSProfile(int smsProfileId, SMSProfileDTO smsProfile)
        {
            var smsProfiles = await _smsProfileRepo.GetAsync(smsProfileId);

            if (smsProfiles == null) {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.SMS_PROFILE_NOT_EXIST);
            }

            smsProfiles.AppName = smsProfiles.AppName.Trim();

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
