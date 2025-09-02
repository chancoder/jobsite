using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace JobSite.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class MembershipProvider : System.Web.Security.MembershipProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public override string ApplicationName
        {
            get { return "JobSiteGeneric"; }
            set { }
        }
        /// <summary>
        /// 
        /// </summary>
        public override bool EnablePasswordReset
        {
            get { return true; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override bool EnablePasswordRetrieval
        {
            get { return false; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override int MaxInvalidPasswordAttempts
        {
            get { return 100; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override int MinRequiredNonAlphanumericCharacters
        {
            get { return 0; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override int MinRequiredPasswordLength
        {
            get { return 6; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override int PasswordAttemptWindow
        {
            get { return 30; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override System.Web.Security.MembershipPasswordFormat PasswordFormat
        {
            get { return System.Web.Security.MembershipPasswordFormat.Clear; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override string PasswordStrengthRegularExpression
        {
            get { return string.Empty; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override bool RequiresQuestionAndAnswer
        {
            get { return false; }
        }
        /// <summary>
        /// 
        /// </summary>
        public override bool RequiresUniqueEmail
        {
            get { return false; }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetNumberOfUsersOnline()
        {
            return 0;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="emailToMatch"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="usernameToMatch"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public override string GetUserNameByEmail(string email)
        {
            System.Web.Security.MembershipUser user = GetUser(email, true);
            if ((user != null))
            {
                return user.UserName;
            }
            return string.Empty;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="providerUserKey"></param>
        /// <param name="userIsOnline"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.User user = usrService.GetByUserGUID((Guid)providerUserKey);
            if ((user != null))
            {
                return new System.Web.Security.MembershipUser(this.ApplicationName, user.UserEmail, user.UserGuid, user.UserEmail, string.Empty, string.Empty, true,false, user.CreatedDate, user.LastLogin.GetValueOrDefault(DateTime.MinValue),
                System.DateTime.MinValue, System.DateTime.MinValue, System.DateTime.MinValue);
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="userIsOnline"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUser GetUser(string username, bool userIsOnline)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.User user = usrService.GetByUserEmail(username);
            
            if (user != null)
            {
                return new System.Web.Security.MembershipUser(this.ApplicationName, user.UserEmail, user.UserGuid, user.UserEmail, string.Empty, string.Empty, true, false, user.CreatedDate, user.LastLogin.GetValueOrDefault(DateTime.MinValue),
                System.DateTime.MinValue, System.DateTime.MinValue, System.DateTime.MinValue);            
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="email"></param>
        /// <param name="passwordQuestion"></param>
        /// <param name="passwordAnswer"></param>
        /// <param name="isApproved"></param>
        /// <param name="providerUserKey"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public override System.Web.Security.MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out System.Web.Security.MembershipCreateStatus status)
        {
            status = System.Web.Security.MembershipCreateStatus.UserRejected;
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="deleteAllRelatedData"></param>
        /// <returns></returns>
        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        public override void UpdateUser(System.Web.Security.MembershipUser user)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.User dbuser = usrService.GetByUserGUID((Guid)user.ProviderUserKey);

            if ((dbuser != null))
            {
                dbuser.UserEmail = user.UserName;
                usrService.Update(dbuser);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public override bool UnlockUser(string userName)
        {
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public override string ResetPassword(string username, string answer)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            string newPassword = JobSite.Services.Membership.GeneratePassword();
            usrService.ChangePasswordByEmail(username, newPassword);
            
            return newPassword;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="oldPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.User user = usrService.GetByUserEmail(username);

            if (user != null)
            {
                if (user.UserPassword == oldPassword)
                {                    
                    usrService.ChangePasswordByUserId(user.UserId, newPassword);
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="newPasswordQuestion"></param>
        /// <param name="newPasswordAnswer"></param>
        /// <returns></returns>
        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public override string GetPassword(string username, string answer)
        {
            return string.Empty;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public override bool ValidateUser(string username, string password)
        {
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.User user = usrService.GetByUserEmail(username);

            if (user != null)
            {
                if (user.UserPassword == password)
                {
                    string ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                    if (string.IsNullOrEmpty(ipAddress))
                        ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                    usrService.UpdateLastLogin(user.UserId, ipAddress);
                    return true;
                }
            }
            
            return false;
        }
    }
}
