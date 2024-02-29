using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace NSP.Common.Validation
{
    public class StringDateFormat : ValidationAttribute
    {
        public string displayName;

        public string dateFormat;

        public StringDateFormat()
        {

            this.dateFormat = Constant.DATE_FORMAT;
        }

        public StringDateFormat(string dateFormat)
        {
            this.dateFormat = dateFormat;
        }


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            var attributes = validationContext.ObjectType.GetProperty(validationContext.MemberName).GetCustomAttributes(typeof(DisplayNameAttribute), true);
            if (attributes != null)
                this.displayName = (attributes[0] as DisplayNameAttribute).DisplayName;
            else
                this.displayName = validationContext.DisplayName;

            //ErrorMessage = MessageRepository.Instance.getTextMessage("MSLSSTD062E", new object[] { displayName, dateFormat });
            ErrorMessage = String.Format(Constant.MSLSSTD062E, new object[] { displayName, dateFormat });

            return base.IsValid(value, validationContext);
        }

        /*public override string FormatErrorMessage(string name)
        {
            
            return base.FormatErrorMessage(
                MessageRepository.Instance.getTextMessage("MSLSSTD062E", new object[] { displayName, dateFormat }));
        }*/

        public override bool IsValid(object value)
        {
            DateTime d;
            bool chValidity = true;
            if (value != null)
            {
                chValidity = DateTime.TryParseExact(
                   value.ToString(),
                   dateFormat,
                   CultureInfo.InvariantCulture,
                   DateTimeStyles.None,
                   out d);
            }
            return chValidity;
        }

    }
}