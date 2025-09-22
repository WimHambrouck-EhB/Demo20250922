using System;
using System.Globalization;

namespace DemoLibrary
{
    public class Persoon
    {
        private readonly TextInfo TextInfo;
        
        private string? _voornaam;

        public string Voornaam
        {
            get { return _voornaam ?? string.Empty; }
            set
            {
                _voornaam = TextInfo.ToTitleCase(value);
            }
        }

        public string Achternaam { get; set; }

        /// <summary>
        /// Geeft volledige naam (voornaam en achternaam) in volgend formaat:
        ///     ACHTERNAAM, Voornaam
        /// </summary>
        public string FullName => $"{Achternaam.ToUpperInvariant()}, {Voornaam}";

        public Persoon()
        {
            // om naam te kunnen formatteren (zie setter Voornaam)
            TextInfo = new CultureInfo("nl-BE").TextInfo;
            Achternaam = string.Empty;
        }
    }
}
