namespace TechStore.Application.Shared
{
    public interface IUseCaseOutputBase
    {

        /// <summary>
        ///     True if the operation was successful
        /// </summary>
        public bool Succeeded { get; set; }

        /// <summary>
        ///     List of errors
        /// </summary>
        public IEnumerable<string> Errors { get; set; }
    }
    public class UseCaseOutputBase: IUseCaseOutputBase
    {
        private static readonly UseCaseOutputBase _success = new UseCaseOutputBase(true);

        /// <summary>
        ///     Failure constructor that takes error messages
        /// </summary>
        /// <param name="errors"></param>
        public UseCaseOutputBase(params string[] errors) : this((IEnumerable<string>)errors)
        {
        }

        /// <summary>
        ///     Failure constructor that takes error messages
        /// </summary>
        /// <param name="errors"></param>
        public UseCaseOutputBase(IEnumerable<string> errors)
        {
            if (errors == null)
            {
                errors = new[] { "Default result error message" };
            }
            Succeeded = false;
            Errors = errors;
        }

        /// <summary>
        /// Constructor that takes whether the result is successful
        /// </summary>
        /// <param name="success"></param>
        protected UseCaseOutputBase(bool success)
        {
            Succeeded = success;
            Errors = new string[0];
        }

        /// <summary>
        ///     True if the operation was successful
        /// </summary>
        public bool Succeeded { get; set; } = true;

        /// <summary>
        ///     List of errors
        /// </summary>
        public IEnumerable<string> Errors { get; set; }

        /// <summary>
        ///     Static success result
        /// </summary>
        /// <returns></returns>
        public static UseCaseOutputBase Success
        {
            get { return _success; }
        }

        /// <summary>
        ///     Failed helper method
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public static UseCaseOutputBase Failed(params string[] errors)
        {
            return new UseCaseOutputBase(errors);
        }

        /// <summary>
        ///     Failed helper method
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public static UseCaseOutputBase Failed(IEnumerable<string> errors)
        {
            return new UseCaseOutputBase(errors);
        }

        public override string ToString()
        {
            if (Succeeded)
                return "Succeeded";
            else
            {
                return string.Join(", ", Errors);
            }
        }
    }
}
