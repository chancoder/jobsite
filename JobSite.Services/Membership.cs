    using Microsoft.VisualBasic;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Diagnostics;
    using System.Web;
    using JobSite.Data;
    using JobSite.Entities;

    namespace JobSite.Services
    {
        /// <summary>
        /// 
        /// </summary>
        public class LogonResult
        {
            /// <summary>
            /// 
            /// </summary>
	        public bool Succeeded;
	        /// <summary>
	        /// 
	        /// </summary>
            public CustomCookie Cookie;
	        /// <summary>
	        /// 
	        /// </summary>
            public string ReturnURL;
	        /// <summary>
	        /// 
	        /// </summary>
            public string username;
        }

        /// <summary>
        /// 
        /// </summary>
        public class CustomCookie
        {
            /// <summary>
            /// 
            /// </summary>
            public string Domain;
	        /// <summary>
	        /// 
	        /// </summary>
            public string Expires;
	        /// <summary>
	        /// 
	        /// </summary>
            public string Name;
	        /// <summary>
	        /// 
	        /// </summary>
            public string Path;
	        /// <summary>
	        /// 
	        /// </summary>
            public bool isSecure;
	        /// <summary>
	        /// 
	        /// </summary>
            public string Value;
        }

        /// <summary>
        /// 
        /// </summary>
        public class Membership
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="username"></param>
            /// <param name="AppName"></param>
            /// <returns></returns>
            public static CustomCookie GenerateAuthCookie(string username, string AppName)
            {            
                CustomCookie cookie = new CustomCookie();
                System.Web.HttpCookie httpCookie = null;

                try
                {
                    System.Web.Security.Membership.ApplicationName = AppName;

                    httpCookie = System.Web.Security.FormsAuthentication.GetAuthCookie(username, false);

                    cookie.Domain = httpCookie.Domain;
                    cookie.Expires = httpCookie.Expires.ToString("yyyy-MM-dd hh:mm:ss");
                    cookie.Name = httpCookie.Name;
                    cookie.Path = httpCookie.Path;
                    cookie.isSecure = httpCookie.Secure;
                    cookie.Value = httpCookie.Value;

                    return cookie;
                }
                catch (Exception ex)
                {
                    throw new Exception("Generate Authentication Cookie Failed", ex);
                    //cookie.Name = "Fail";
                    //cookie.Value = "Fail";
                    //return cookie;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="username"></param>
            /// <param name="password"></param>
            /// <param name="AppName"></param>
            /// <returns></returns>
            /// <remarks>Used by JobSite.Service</remarks>
            public static bool CheckAuthentication(string username, string password, string AppName)
            {
                try
                {
                    System.Web.Security.Membership.ApplicationName = AppName;
                    return System.Web.Security.Membership.ValidateUser(username, password);

                }
                catch (Exception ex)
                {
                    throw new Exception("Check Authentication Failed", ex);
                    //return false;
                }

            }
            
            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <param name="role"></param>
            /// <param name="AppName"></param>
            /// <returns></returns>
            public static bool CheckRolesForUser(string userName, string role, string AppName)
            {
                try
                {
                    System.Web.Security.Membership.ApplicationName = AppName;
                    System.Web.Security.Roles.ApplicationName = AppName;
                    return System.Web.Security.Roles.IsUserInRole(userName, role);
                }
                catch (Exception ex)
                {
                    throw new Exception("CheckRolesForUser Failed", ex);
                    //return false;
                }

            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="CookieAuthString"></param>
            /// <param name="AppName"></param>
            /// <returns></returns>
            /// <remarks>Used by JobSite.Service</remarks>
            public static string GetMembershipUserName(string CookieAuthString, string AppName)
            {
                try
                {
                    System.Web.Security.Membership.ApplicationName = AppName;

                    System.Web.Security.FormsAuthenticationTicket ticket = System.Web.Security.FormsAuthentication.Decrypt(CookieAuthString);

                    return System.Web.Security.Membership.GetUser(ticket.Name).UserName.ToString();

                }
                catch (Exception ex)
                {
                    throw new Exception("Get MembershipGUID Failed", ex);
                    //return "Fail";
                }

            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="CookieAuthString"></param>
            /// <returns></returns>
            public static string GetUsername(string CookieAuthString)
            {
                try
                {
                    System.Web.Security.FormsAuthenticationTicket ticket = System.Web.Security.FormsAuthentication.Decrypt(CookieAuthString);

                    return ticket.Name;

                }
                catch (Exception ex)
                {
                    throw new Exception("Get Username Failed", ex);
                    //return "Fail";
                }

            }
            
            //public static bool IsContentManagerForHost(int hostId)
            //{
            //    if ((HttpContext.Current.User != null) && HttpContext.Current.User.IsInRole("SuperContentManager"))
            //    {
            //        return true;
            //    }
            //    else if ((HttpContext.Current.User != null) && HttpContext.Current.User.IsInRole("ContentManager"))
            //    {
            //        return Eteach.Data.Logic.Membership.IsContentManagerForHost(hostId, (Guid)System.Web.Security.Membership.GetUser().ProviderUserKey);
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}

            /// <summary>
            /// 
            /// </summary>
            /// <param name="user"></param>
            /// <returns></returns>
            public static int Create(User user)
            {
                if (user == null)
                {
                    throw new Exception("Failed to create a new user, user is null");
                }
                if (string.IsNullOrEmpty(user.UserPassword))
                {
                    user.UserPassword = GeneratePassword();
                }
                //Eteach.Workflow.Users.ResetUserCache(user.Email);
                UserService usrService = new UserService();
                usrService.Insert(user);

                //update subscribers and change to userid
                //Eteach.Workflow.BulkEmail.UpdateSubscribers(user);

                return user.UserId;
            }

            /// <summary>
            ///   Update a user
            /// </summary>
            /// <param name="user">The user</param>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  13/12/2005  Created
            /// </history>
            public static void Update(User user)
            {
                User cur = GetUser();

                UserService usrService = new UserService();
                usrService.Update(user);
                //Eteach.Workflow.Users.ResetUserCache(user.Email);

                if ((cur != null) && !(user.UserEmail == cur.UserEmail))
                {
                    //Eteach.Workflow.Users.ResetUserCache(cur.Email);

                    //update subscribers and change to userid
                    //Eteach.Workflow.BulkEmail.UpdateSubscribers(user);

                    //If email address changed then reflect changes in the bulletins
                    //Eteach.Workflow.Bulletin.UpdateSubscriberEmailByEmail(cur.Email, user.Email);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public static void UpdateLastLogin()
            {
                UpdateLastLogin(GetUserId());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userID"></param>
            public static void UpdateLastLogin(int userID)
            {
                UserService usrService = new UserService();
                usrService.UpdateLastLogin(userID, string.Empty);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public static User GetUser()
            {
                UserService usrService = new UserService();
                return usrService.GetByUserId(GetUserId());
            }       
            
            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <returns></returns>
            public static User GetUserByUsername(string userName)
            {
                UserService usrService = new UserService();
                return usrService.GetByUserEmail(userName);               
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="cookieAuthString"></param>
            /// <param name="newPassword"></param>
            public static void ChangePasswordByAuthString(string cookieAuthString, string newPassword)
            {
                try
                {
                    string userName = GetMembershipUserName(cookieAuthString, "JobSiteGeneric");
                    ChangePasswordByEmail(userName, newPassword);
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to change user's password.", ex);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="username"></param>
            /// <param name="newPassword"></param>
            public static void ChangePasswordByEmail(string username, string newPassword)
            {
                try
                {
                    UserService usrService = new UserService();
                    usrService.ChangePasswordByEmail(username, newPassword);
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to change user's password.", ex);
                }
            }           

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <returns></returns>
            public static bool IsExistingUser(string userName)
            {
                if (System.Web.Security.Membership.GetUser(userName) == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

            /// <summary>
            ///   Returns a list of roles for the current user
            /// </summary>
            /// <returns>An array of strings containing roles for the current user</returns>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  12/01/2006  Created
            /// </history>
            public static string[] GetRoles()
            {
                return System.Web.Security.Roles.GetRolesForUser();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <returns></returns>
            public static string[] GetRoles(string userName)
            {
                return System.Web.Security.Roles.GetRolesForUser(userName);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <param name="roleName"></param>
            /// <returns></returns>
            public static bool IsInRole(string userName, string roleName)
            {
                foreach (string r in GetRoles(userName))
                {
                    if (string.Compare(r, roleName, true) == 0)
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
            public static bool IsInRole(string roleName)
            {
                int userId = GetUserId();
                foreach (string r in GetRolesForUser(userId))
                {
                    if (string.Compare(r, roleName, true) == 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userID"></param>
            /// <returns></returns>
            public static List<Role> GetAllRoles(int userID)
            {
                List<Role> list = new List<Role>();

                TbxUserRoleService usrRoleService = new TbxUserRoleService();
                TList<TbxUserRole> roles = usrRoleService.GetByUserId(userID);
                RoleService roleServ = new RoleService();
                foreach (TbxUserRole role in roles)
                {
                    Role roleObj = roleServ.GetByRoleId(role.RoleId);
                    if (roleObj != null)
                        list.Add(roleObj);
                }

                return list;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userID"></param>
            /// <returns></returns>
            public static string[] GetRolesForUser(int userID)
            {
                TbxUserRoleService usrRoleService = new TbxUserRoleService();
                return usrRoleService.GetRolesByUser(userID);
                //List<string> list = new List<string>();
                //TbxUserRoleService usrRoleService = new TbxUserRoleService();
                //TList<TbxUserRole> roles = usrRoleService.GetByUserId(userID);
                //RoleService roleServ = new RoleService();
                //foreach (TbxUserRole role in roles)
                //{
                //    Role roleObj = roleServ.GetByRoleId(role.RoleId);
                //    if (roleObj != null)
                //        list.Add(roleObj.RoleName);
                //}
                //return list.ToArray();
            }

            /// <summary>
            ///   Removes the specified user from the specified role
            /// </summary>
            /// <param name="userName">The user name to remove from the specified role</param>
            /// <param name="roleName">The role to remove the specified user name from</param>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  19/01/2006  Created
            ///   [rb]  13/02/2006  Added check to see whether the user is in the role before attempting to remove the role
            /// </history>
            public static void RemoveRole(string userName, string roleName)
            {
                if (string.IsNullOrEmpty(userName))
                {
                    throw new Exception("Failed to remove user from the role, null username.");
                }
                else if (string.IsNullOrEmpty(roleName))
                {
                    throw new Exception("Failed to remove user from the role, null rolename.");
                }
                else
                {
                    try
                    {
                        if (System.Web.Security.Roles.IsUserInRole(userName, roleName))
                        {
                            System.Web.Security.Roles.RemoveUserFromRole(userName, roleName);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to remove user from the role.", ex);
                    }
                }
            }
            /// <summary>
            ///   Adds the specified user to the specified role
            /// </summary>
            /// <param name="userName">The user name to add to the specified role</param>
            /// <param name="roleName">The role to add the specified user name to</param>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  19/01/2006  Created
            /// </history>
            public static void AddRole(string userName, string roleName)
            {
                if (string.IsNullOrEmpty(userName))
                {
                    throw new Exception("Failed to add user to role, null username.");
                }
                else if (string.IsNullOrEmpty(roleName))
                {
                    throw new Exception("Failed to add user to role, null rolename.");
                }
                else
                {
                    try
                    {
                        if (!System.Web.Security.Roles.IsUserInRole(userName, roleName))
                        {
                            System.Web.Security.Roles.AddUserToRole(userName, roleName);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to add user to role.", ex);
                    }
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userId"></param>
            /// <param name="roleId"></param>
            public static void AddRole(int userId, int roleId)
            {
                TbxUserRole usrRole = new TbxUserRole();
                usrRole.UserId = userId;
                usrRole.RoleId = roleId;
                TbxUserRoleService usrRoleService = new TbxUserRoleService();
                usrRoleService.Insert(usrRole);
            }

            /// <summary>
            ///   Returns the current user's ID
            /// </summary>
            /// <returns>The current user's ID</returns>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  13/01/2006  Created
            /// </history>
            public static Guid GetUserGuId()
            {
                Guid userId = Guid.Empty;
                try
                {
                    System.Web.Security.MembershipUser user = System.Web.Security.Membership.GetUser();
                    if (user == null && (HttpContext.Current.User != null) && (HttpContext.Current.User.Identity != null) && HttpContext.Current.User.Identity.IsAuthenticated)
                    {
                        user = System.Web.Security.Membership.GetUser(HttpContext.Current.User.Identity.Name);
                    }
                    if ((user != null))
                    {
                        userId = (Guid)user.ProviderUserKey;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to retrieve the current user's ID.", ex);
                }
                if (userId == Guid.Empty)
                {
                    throw new Exception("Failed to retrieve the current user's ID.");
                }
                return userId;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public static int GetUserId()
            {
                int userId = 0;
                try
                {
                    System.Web.Security.MembershipUser user = System.Web.Security.Membership.GetUser();
                    if (user == null && (HttpContext.Current.User != null) && (HttpContext.Current.User.Identity != null) && HttpContext.Current.User.Identity.IsAuthenticated)
                    {                        
                        user = System.Web.Security.Membership.GetUser(HttpContext.Current.User.Identity.Name);                        
                    }
                    if (user != null)
                    {
                        UserService usrService = new UserService();
                        User usr = usrService.GetByUserEmail(user.Email);
                        if(user != null)
                            userId = usr.UserId;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to retrieve the current user's ID.", ex);
                }
                if (userId <= 0)
                {
                    throw new Exception("Failed to retrieve the current user's ID.");
                }
                return userId;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <returns></returns>
            public static Guid GetUserGuId(string userName)
            {
                Guid userId = Guid.Empty;

                System.Web.Security.MembershipUser user = System.Web.Security.Membership.GetUser(userName);
                if ((user != null))
                {
                    userId = (Guid)user.ProviderUserKey;
                }

                return userId;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userName"></param>
            /// <returns></returns>
            public static int GetUserId(string userName)
            {
                UserService usrService = new UserService();
                User usr = usrService.GetByUserEmail(userName);

                if (usr != null)
                    return usr.UserId;
                else
                    return 0;
            }
            
            /// <summary>
            ///   Deletes a user
            /// </summary>
            /// <param name="user">User to be deleted</param>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  13/01/2006  Created
            /// </history>
            public static void Delete(User user)
            {
                if (user == null)
                {
                    throw new Exception("Failed to delete user. Null user");
                }
                else
                {
                    ////delete subscriptions
                    //foreach (Eteach.Entity.BulkEmail.Subscriber su in Eteach.Workflow.BulkEmail.GetSubscribers(user.ID))
                    //{
                    //    Eteach.Workflow.BulkEmail.Delete(su);
                    //}
                    ////delete user
                    //Eteach.Workflow.Users.ResetUserCache(user.Email);
                    //Eteach.Workflow.Users.ResetUserCache(user.ID);
                    UserService usrService = new UserService();
                    usrService.Delete(user);
                }
            }

            /// <summary>
            ///   Generates a random password 9 characters long
            /// </summary>
            /// <returns>A string containing a random password 9 characters long</returns>
            /// <remarks></remarks>
            /// <history>
            ///   [rb]  13/01/2006  Created
            /// </history>
            public static string GeneratePassword()
            {
                string[] passwords = {
		        "apple",
		        "orange",
		        "mango",
		        "melon",
		        "lemon",
		        "guava",
		        "ant",
		        "spider",
		        "snake",
		        "peanut"
	        };
                System.Random randomNumber = new System.Random();
                return passwords[randomNumber.Next(0, 9)] + randomNumber.Next(100, 999) + passwords[randomNumber.Next(0, 9)];
            }
    
            //public static void UpdateAccess(Guid userID, string access, string access2)
            //{
            //    if (userID.Equals(Guid.Empty))
            //    {
            //        throw new Exception("Failed to update access.  Null userID");
            //    }
            //    else
            //    {
            //        Eteach.Data.Logic.Membership.UpdateAccess(userID, access, access2);
            //        Eteach.Workflow.Users.ResetUserCache(userID);
            //    }
            //}

          
            //public static void GetAccess(Guid userId, ref string access, ref string access2)
            //{
            //    if (userId.Equals(Guid.Empty))
            //    {
            //        throw new Exception("Failed to update access.  Null userID");
            //    }
            //    else
            //    {
            //        Eteach.Data.Logic.Membership.GetAccess(userId, access, access2);
            //    }
            //}

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userID"></param>
            /// <returns></returns>
            public static string GetFullname(int userID)
            {
                UserService usrService = new UserService();
                User usr = usrService.GetByUserId(userID);
                if ((usr != null))
                {
                    if (string.IsNullOrEmpty(usr.FirstName) && string.IsNullOrEmpty(usr.LastName))
                        return usr.FirstName + " " + usr.LastName;
                    else if (string.IsNullOrEmpty(usr.FirstName))
                        return usr.FirstName;
                    else if (string.IsNullOrEmpty(usr.LastName))
                        return usr.LastName;
                    return "<Unknown> Name";
                }
                return "<Unknown> Name";
            }        
        }
    }