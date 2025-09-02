using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace JobSite.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class CustomException : System.Exception
    {

        private bool _reportByEmail = true;

        private bool _displayToUser = true;
        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        public CustomException()
            : base()
        {
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        public CustomException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        /// <param name="reportByEmail">Identifies whether to report this to the errors mailbox.</param>
        public CustomException(string message, bool reportByEmail)
            : base(message)
        {
            _reportByEmail = reportByEmail;
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        /// <param name="reportByEmail">Identifies whether to report this to the errors mailbox.</param>
        /// <param name="displayToUser">Identifies whether to display this to the user.</param>
        public CustomException(string message, bool reportByEmail, bool displayToUser)
            : base(message)
        {
            _reportByEmail = reportByEmail;
            _displayToUser = displayToUser;
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        /// <param name="innerException">The originating exception.</param>
        public CustomException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        /// <param name="innerException">The originating exception.</param>
        /// <param name="reportByEmail">Identifies whether to report this to the errors mailbox.</param>
        public CustomException(string message, Exception innerException, bool reportByEmail)
            : base(message, innerException)
        {
            _reportByEmail = reportByEmail;
        }

        /// <summary>
        /// Constructs a new exception.
        /// </summary>
        /// <param name="message">Description of the exception.</param>
        /// <param name="innerException">The originating exception.</param>
        /// <param name="reportByEmail">Identifies whether to report this to the errors mailbox.</param>
        /// <param name="displayToUser">Identifies whether to display this to the user.</param>
        public CustomException(string message, Exception innerException, bool reportByEmail, bool displayToUser)
            : base(message, innerException)
        {
            _reportByEmail = reportByEmail;
            _displayToUser = displayToUser;
        }
        /// <summary>
        /// 
        /// </summary>
        public bool ReportByEmail
        {
            get { return _reportByEmail; }
            set { _reportByEmail = value; }
        }
        /// <summary>
        /// 
        /// </summary>
        public bool DisplayToUser
        {
            get { return _displayToUser; }
            set { _displayToUser = value; }
        }
    }
}
