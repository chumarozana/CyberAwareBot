using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    public class ResponseEngine
    {
        private Dictionary<string, Func<string, string>> _responseMap;

        public ResponseEngine()
        {
            InitializeResponseMap();
        }

        private void InitializeResponseMap()
        {
            _responseMap = new Dictionary<string, Func<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                // GREETINGS & GENERAL (from both)
                { "how are you", (name) => $"I'm just code, {name}, but I'm functioning well and here to keep you safe online!" },
                { "purpose", (name) => $"My purpose, {name}, is to teach you cybersecurity awareness and protect you from online threats in South Africa." },
                { "your purpose", (name) => $"My purpose, {name}, is to teach you cybersecurity awareness and protect you from online threats. " },
                
                // HELP & TOPICS (from ResponseHandler - more detailed)
                { "what can i ask", (name) => GetHelpMessage(name) },
                { "help", (name) => GetHelpMessage(name) },
                { "topics", (name) => GetHelpMessage(name) },
                
                // PASSWORD (combined best from both)
                { "password", (name) => GetPasswordAdvice(name) },
                { "passwords", (name) => GetPasswordAdvice(name) },
                
                // PHISHING (from ResponseHandler - more detailed)
                { "phish", (name) => GetPhishingAdvice(name) },
                { "phishing", (name) => GetPhishingAdvice(name) },
                
                // BROWSING (from ResponseHandler - more detailed)
                { "browsing", (name) => GetBrowsingAdvice(name) },
                { "safe browsing", (name) => GetBrowsingAdvice(name) },
                
                // MALWARE (from ResponseHandler)
                { "malware", (name) => GetMalwareAdvice(name) },
                { "virus", (name) => GetMalwareAdvice(name) },
                
                // SOCIAL ENGINEERING (from ResponseHandler)
                { "social engineering", (name) => GetSocialEngineeringAdvice(name) },
                { "social", (name) => GetSocialEngineeringAdvice(name) },
                
                // ADDITIONAL TOPICS (from ResponseEngine - simplified)
                { "safe internet", (name) => GetSafeInternetAdvice(name) },
                { "internet safety", (name) => GetSafeInternetAdvice(name) },
                { "online safety", (name) => GetSafeInternetAdvice(name) },
                
                // THANKS (from both)
                { "thanks", (name) => $"You're very welcome, {name}! Stay vigilant online! 👍" },
                { "thank you", (name) => $"My pleasure, {name}! Keep learning and stay protected! 🙏" },
                
                // EXIT (handled separately in Chatbot)
            };
        }

        public string GetResponse(string userInput, string userName)
        {
            // First, check for exact matches in the dictionary
            foreach (var kvp in _responseMap)
            {
                if (userInput.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value(userName);
                }
            }

            // If no match found, return default response
            return GetDefaultResponse(userName);
        }

        // COMBINED PASSWORD ADVICE (takes best from both)
        private string GetPasswordAdvice(string name)
        {
            // From ResponseHandler: Detailed advice
            // From ResponseEngine: "Use strong passwords with numbers, symbols, and avoid reusing them"
            return $"{name}, here are SAFE PASSWORD practices:\n\n" +
                   "🔐 " + GetPasswordTip() + "\n" +
                   "🔐 Use at least 12 characters with uppercase, lowercase, numbers, and symbols\n" +
                   "🔐 Never reuse passwords across different accounts\n" +
                   "🔐 Enable Two-Factor Authentication (2FA) whenever possible\n" +
                   "🔐 Use a reputable password manager like Bitwarden or LastPass\n" +
                   "🔐 Avoid using personal info like birthdays, pet names, or 'password123'\n\n" +
                   "💡 PRO TIP: A passphrase like 'PurpleTiger$JumpsOver42!' is both strong AND memorable!";
        }

        private string GetPasswordTip()
        {
            return "Use strong passwords with numbers, symbols, and avoid reusing them!";
        }

        // COMBINED PHISHING ADVICE (from ResponseHandler - more detailed)
        private string GetPhishingAdvice(string name)
        {
            return $"{name}, PHISHING is when attackers trick you into giving personal information!\n\n" +
                   "" + GetPhishingTip() + "\n\n" +
                   " RED FLAGS TO WATCH:\n" +
                   "   • Urgent language like 'Your account will be closed!'\n" +
                   "   • Spelling and grammar mistakes\n" +
                   "   • Suspicious sender email addresses\n" +
                   "   • Requests for personal information\n" +
                   "   • Unexpected attachments or links\n\n" +
                   " Always double check links carefully before clicking!";
        }

        private string GetPhishingTip()
        {
            return "Phishing is when attackers trick you into giving personal information. Always check links carefully.";
        }

        // COMBINED BROWSING ADVICE (from ResponseHandler - more detailed)
        private string GetBrowsingAdvice(string name)
        {
            return $"{name}, practice SAFE BROWSING habits:\n\n" +
                   " " + GetBrowsingTip() + "\n\n" +
                   "✅DO's:\n" +
                   "   • Look for 'https://' and the padlock icon in the address bar\n" +
                   "   • Keep your browser and extensions updated\n" +
                   "   • Use ad-blockers and privacy extensions\n" +
                   "   • Clear your cache and cookies regularly\n\n" +
                   "❌ DON'Ts:\n" +
                   "   • Avoid clicking on pop-up ads\n" +
                   "   • Don't download files from untrusted sources\n" +
                   "   • Never ignore security warnings";
        }

        private string GetBrowsingTip()
        {
            return "Only visit secure websites (https) and avoid suspicious downloads.";
        }

        // MALWARE ADVICE (from ResponseHandler)
        private string GetMalwareAdvice(string name)
        {
            return $"{name}, protect yourself from MALWARE (Malicious Software):\n\n" +
                   " COMMON TYPES:\n" +
                   "   • Viruses - Attach to clean files\n" +
                   "   • Ransomware - Locks your files for payment\n" +
                   "   • Spyware - Steals your information\n" +
                   "   • Trojans - Disguised as legitimate software\n\n" +
                   "   PROTECTION TIPS:\n" +
                   "   ✓ Install reputable antivirus software and keep it updated\n" +
                   "   ✓ Don't download attachments from unknown senders\n" +
                   "   ✓ Avoid pirated software or cracked applications\n" +
                   "   ✓ Keep your operating system updated\n" +
                   "   ✓ Use a firewall to monitor network traffic\n\n" +
                   "   In South Africa, ransomware attacks are increasing. Always backup your data!";
        }

        // SOCIAL ENGINEERING ADVICE (from ResponseHandler)
        private string GetSocialEngineeringAdvice(string name)
        {
            return $"{name}, SOCIAL ENGINEERING is psychological manipulation:\n\n" +
                   "   COMMON TACTICS:\n" +
                   "   • Pretending to be from your bank, IT support, or police\n" +
                   "   • Creating fake urgency or fear\n" +
                   "   • Offering too-good-to-be-true deals\n" +
                   "   • Impersonating someone you know\n\n" +
                   "   PROTECT YOURSELF:\n" +
                   "   • NEVER share passwords or OTPs with anyone, even if they claim to be from your bank!\n" +
                   "   • Verify unexpected requests through a different communication channel\n" +
                   "   • Be suspicious of urgent or threatening messages\n" +
                   "   • Remember: legitimate organisations won't ask for sensitive info via phone/email\n" +
                   "   • When in doubt, hang up and call the official number";
        }

        private string GetSafeInternetAdvice(string name)
        {
            return $"{name}, here are my top SAFE INTERNET tips:\n\n" +
                   " " + GetBrowsingTip() + "\n" +
                   " " + GetPasswordTip() + "\n" +
                   " " + GetPhishingTip() + "\n\n" +
                   "Remember: Think before you click! Stay safe online! ";
        }


        private string GetHelpMessage(string name)
        {
            return $"Great question, {name}! Here's what I can help you with:\n\n" +
                   "=========================================================================\n" +
                   "  TOPIC                WHAT YOU WILL LEARN\n" +
                   "=========================================================================\n" +
                   "  PASSWORD             Creating strong, memorable passwords\n" +
                   "  PHISHING             Spotting fake emails and messages\n" +
                   "  BROWSING             Safe internet browsing practices\n" +
                   "  MALWARE              Protection against viruses and ransomware\n" +
                   "  SOCIAL ENGINEERING   Recognising manipulation tactics\n" +
                   "  SCAM                 Common South African scams to avoid\n" +
                   "  2FA                  Two-Factor Authentication benefits\n" +
                   "=========================================================================\n\n" +
                   "Try asking: 'Tell me about passwords' or 'What is phishing?'\n" +
                   "Type 'exit' or 'goodbye' to end our conversation.";
        }

        private string GetDefaultResponse(string name)
        {
            return $" I'm sorry {name}, I didn't quite understand that. Could you please rephrase?\n\n" +
                   $" Try asking about: passwords, phishing, browsing, malware, or social engineering.\n" +
                   $" Type 'help' to see all available topics.";
        }
    }
}