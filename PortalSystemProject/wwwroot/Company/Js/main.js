
    const citiesByCountry = {
        "Egypt": ["Cairo", "Alexandria", "Giza", "Mansoura", "Aswan", "Luxor"],
    "Saudi Arabia": ["Riyadh", "Jeddah", "Mecca", "Medina", "Dammam"],
    "United Arab Emirates": ["Dubai", "Abu Dhabi", "Sharjah", "Ajman"],
    "Kuwait": ["Kuwait City", "Salmiya", "Hawalli"],
    "Qatar": ["Doha", "Al Wakrah", "Al Rayyan"],
    "Bahrain": ["Manama", "Muharraq", "Riffa"],
    "Jordan": ["Amman", "Zarqa", "Irbid"],
    "Lebanon": ["Beirut", "Tripoli", "Sidon"],
    "Morocco": ["Casablanca", "Rabat", "Marrakesh"],
    "Algeria": ["Algiers", "Oran", "Constantine"],
    "Tunisia": ["Tunis", "Sfax", "Sousse"],
    "Libya": ["Tripoli", "Benghazi", "Misrata"],
    "Yemen": ["Sana'a", "Aden", "Taiz"],
    "Oman": ["Muscat", "Salalah", "Sohar"],
    "Palestine": ["Gaza", "Nablus", "Ramallah"],
    "Sudan": ["Khartoum", "Omdurman", "Port Sudan"]
        };

    $("#Country").on("change", function () {
            const selectedCountry = $(this).val();
    const cities = citiesByCountry[selectedCountry] || [];
    $("#City").empty().append('<option value="">-- Select City --</option>');
            cities.forEach(city => {
        $("#City").append(`<option value="${city}">${city}</option>`);
            });
        });
