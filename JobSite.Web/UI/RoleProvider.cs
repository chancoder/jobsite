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
    public class RoleProvider : System.Web.Security.RoleProvider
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
        /// <param name="roleName"></param>
        public override void CreateRole(string roleName)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleName"></param>
        /// <param name="throwOnPopulatedRole"></param>
        /// <returns></returns>
        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string[] GetAllRoles()
        {
            return JobSite.Services.Membership.GetRoles();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public override bool RoleExists(string roleName)
        {
            string[] tmpRoles = GetAllRoles();
            foreach (string s in tmpRoles)
            {
                if (string.Compare(s, roleName, true) == 0)
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public override string[] GetUsersInRole(string roleName)
        {
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleName"></param>
        /// <param name="usernameToMatch"></param>
        /// <returns></returns>
        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="usernames"></param>
        /// <param name="roleNames"></param>
        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            foreach (string username in usernames)
            {
                JobSite.Services.TbxUserRoleService usrRoleService = new JobSite.Services.TbxUserRoleService();
                int userID = JobSite.Services.Membership.GetUserId(username);
                if (userID > 0)               
                    usrRoleService.AddRolesToUser(userID, roleNames);                                    
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="usernames"></param>
        /// <param name="roleNames"></param>
        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            //foreach (string username in usernames)
            //{
            //    JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            //    Guid userID = JobSite.Services.Users.GetUserId(username);
            //    if (!(userID == Guid.Empty))
            //    {
            //        foreach (string roleName in roleNames)
            //        {
            //            Jobsite.Workflow.Users.RemoveUserFromRole(userID, roleName);
            //        }
            //    }
            //}            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public override string[] GetRolesForUser(string username)
        {
            JobSite.Services.TbxUserRoleService usrroleService = new JobSite.Services.TbxUserRoleService();
            return usrroleService.GetRolesByUser(username);            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public override bool IsUserInRole(string username, string roleName)
        {
            string[] roles = GetRolesForUser(username);
            if ((roles != null))
            {
                foreach (string s in roles)
                {
                    if (string.Compare(s, roleName, true) == 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
