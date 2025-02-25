namespace GameZone.Attributes
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;

        public MaxFileSizeAttribute(int maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid
            (object? value, ValidationContext validationContext)
        {
            //Convert value from object to File
            var file = value as IFormFile;
            if (file != null)
            {
                
                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult($"Maximum allwed size is {_maxFileSize} bytes");
                }
            }
            return ValidationResult.Success;
        }
    }
}
