using System.ServiceModel;

namespace PattyPartyServices
{
    /// <summary>
    /// REQUIRED SERVICE (WSDL / SOAP): Number2Words, Service 20 from the List of Required Services.
    /// Converts a phone number into an easy-to-remember vanity string using the standard
    /// phone keypad (2 = ABC, 3 = DEF, 4 = GHI, 5 = JKL, 6 = MNO, 7 = PQRS, 8 = TUV, 9 = WXYZ).
    /// Patty Party uses it to turn the ordering hotline into a memorable number, e.g. 1-800-PATTY-PARTY.
    /// </summary>
    [ServiceContract(Namespace = ServiceCommon.ContractNamespace)]
    public interface INumber2Words
    {
        /// <summary>
        /// Converts a string of digits into an easy-to-remember character/digit string.
        /// </summary>
        /// <param name="number">Phone number or digit string. Spaces, dashes and parentheses are ignored.</param>
        /// <returns>
        /// The vanity version of the number, for example "18002874377" returns "1-800-BURGERS".
        /// Digits 0 and 1 stay as digits. On bad input the string starts with "Error:".
        /// </returns>
        [OperationContract]
        string Number2Words(string number);
    }
}
