using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NSP.Common.Validation
{
    public class Mandatory : ValidationAttribute
    {


        public string displayName;

        /*public override string FormatErrorMessage(string name)
        {
          
            return base.FormatErrorMessage(
                MessageRepository.Instance.getTextMessage("MSLSSTD005E", new object[] { displayName }));
        }*/


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            var attributes = validationContext.ObjectType.GetProperty(validationContext.MemberName).GetCustomAttributes(typeof(DisplayNameAttribute), true);
            if (attributes != null)
                this.displayName = (attributes[0] as DisplayNameAttribute).DisplayName;
            else
                this.displayName = validationContext.DisplayName;

            //ErrorMessage = MessageRepository.Instance.getTextMessage("MSLSSTD005E", new object[] { displayName });
            ErrorMessage = String.Format(Constant.MCSTSTD004E, new object[] { displayName });
            return base.IsValid(value, validationContext);
        }

        public override bool IsValid(object value)
        {
            return value != null && value.ToString() != "";
        }
    }
}