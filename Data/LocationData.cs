namespace CreateX2026.Data
{
    public static class LocationData
    {
        public static readonly Dictionary<string, List<string>> StateDistricts = new()
        {
          
    // ---------------- STATES ----------------

    ["Tamil Nadu"] = new List<string>
    {
        "Ariyalur","Chengalpattu","Chennai","Coimbatore","Cuddalore",
        "Dharmapuri","Dindigul","Erode","Kallakurichi","Kanchipuram",
        "Kanyakumari","Karur","Krishnagiri","Madurai","Mayiladuthurai",
        "Nagapattinam","Namakkal","Nilgiris","Perambalur","Pudukkottai",
        "Ramanathapuram","Ranipet","Salem","Sivaganga","Tenkasi",
        "Thanjavur","Theni","Thoothukudi","Tiruchirappalli","Tirunelveli",
        "Tirupathur","Tiruppur","Tiruvallur","Tiruvannamalai","Tiruvarur",
        "Vellore","Viluppuram","Virudhunagar"
    },

    ["Andhra Pradesh"] = new List<string>
    {
        "Alluri Sitharama Raju","Anakapalli","Anantapur","Annamayya",
        "Bapatla","Chittoor","Dr. B.R. Ambedkar Konaseema","East Godavari",
        "Eluru","Guntur","Kakinada","Krishna","Kurnool","Manyam","NTR",
        "Nandyal","Nellore","Palnadu","Prakasam","Sri Sathya Sai",
        "Srikakulam","Tirupati","Visakhapatnam","Vizianagaram",
        "West Godavari","YSR Kadapa"
    },

    ["Arunachal Pradesh"] = new List<string>
    {
        "Anjaw","Changlang","Dibang Valley","East Kameng","East Siang",
        "Kamle","Kra Daadi","Kurung Kumey","Lepa Rada","Lohit",
        "Longding","Lower Dibang Valley","Lower Siang","Lower Subansiri",
        "Namsai","Pakke Kessang","Papum Pare","Shi Yomi","Siang",
        "Tawang","Tirap","Upper Dibang Valley","Upper Siang",
        "Upper Subansiri","West Kameng","West Siang"
    },

    ["Assam"] = new List<string>
    {
        "Baksa","Barpeta","Biswanath","Bongaigaon","Cachar","Charaideo",
        "Chirang","Darrang","Dhemaji","Dhubri","Dibrugarh","Dima Hasao",
        "Goalpara","Golaghat","Hailakandi","Hojai","Jorhat","Kamrup",
        "Kamrup Metropolitan","Karbi Anglong","Karimganj","Kokrajhar",
        "Lakhimpur","Majuli","Morigaon","Nagaon","Nalbari","Sivasagar",
        "Sonitpur","South Salmara-Mankachar","Tinsukia","Udalguri",
        "West Karbi Anglong"
    },

    ["Bihar"] = new List<string>
    {
        "Araria","Arwal","Aurangabad","Banka","Begusarai","Bhagalpur",
        "Bhojpur","Buxar","Darbhanga","East Champaran","Gaya","Gopalganj",
        "Jamui","Jehanabad","Kaimur","Katihar","Khagaria","Kishanganj",
        "Lakhisarai","Madhepura","Madhubani","Munger","Muzaffarpur",
        "Nalanda","Nawada","Patna","Purnia","Rohtas","Saharsa",
        "Samastipur","Saran","Sheikhpura","Sheohar","Sitamarhi",
        "Siwan","Supaul","Vaishali","West Champaran"
    },

    ["Chhattisgarh"] = new List<string>
    {
        "Balod","Baloda Bazar","Balrampur","Bastar","Bemetara","Bijapur",
        "Bilaspur","Dantewada","Dhamtari","Durg","Gariaband",
        "Gaurela-Pendra-Marwahi","Janjgir-Champa","Jashpur","Kabirdham",
        "Kanker","Kondagaon","Korba","Koriya","Mahasamund","Mungeli",
        "Narayanpur","Raigarh","Raipur","Rajnandgaon","Sukma",
        "Surajpur","Surguja"
    },

    ["Goa"] = new List<string> { "North Goa", "South Goa" },

    ["Gujarat"] = new List<string>
    {
        "Ahmedabad","Amreli","Anand","Aravalli","Banaskantha","Bharuch",
        "Bhavnagar","Botad","Chhota Udaipur","Dahod","Dang",
        "Devbhoomi Dwarka","Gandhinagar","Gir Somnath","Jamnagar",
        "Junagadh","Kheda","Kutch","Mahisagar","Mehsana","Morbi",
        "Narmada","Navsari","Panchmahal","Patan","Porbandar","Rajkot",
        "Sabarkantha","Surat","Surendranagar","Tapi","Vadodara","Valsad"
    },

    ["Haryana"] = new List<string>
    {
        "Ambala","Bhiwani","Charkhi Dadri","Faridabad","Fatehabad",
        "Gurugram","Hisar","Jhajjar","Jind","Kaithal","Karnal",
        "Kurukshetra","Mahendragarh","Nuh","Palwal","Panchkula",
        "Panipat","Rewari","Rohtak","Sirsa","Sonipat","Yamunanagar"
    },

    ["Himachal Pradesh"] = new List<string>
    {
        "Bilaspur","Chamba","Hamirpur","Kangra","Kinnaur","Kullu",
        "Lahaul and Spiti","Mandi","Shimla","Sirmaur","Solan","Una"
    },

    ["Jharkhand"] = new List<string>
    {
        "Bokaro","Chatra","Deoghar","Dhanbad","Dumka","East Singhbhum",
        "Garhwa","Giridih","Godda","Gumla","Hazaribagh","Jamtara",
        "Khunti","Koderma","Latehar","Lohardaga","Pakur","Palamu",
        "Ramgarh","Ranchi","Sahibganj","Seraikela Kharsawan","Simdega",
        "West Singhbhum"
    },

    ["Karnataka"] = new List<string>
    {
        "Bagalkot","Ballari","Belagavi","Bengaluru Rural","Bengaluru Urban",
        "Bidar","Chamarajanagar","Chikballapur","Chikkamagaluru",
        "Chitradurga","Dakshina Kannada","Davanagere","Dharwad","Gadag",
        "Hassan","Haveri","Kalaburagi","Kodagu","Kolar","Koppal",
        "Mandya","Mysuru","Raichur","Ramanagara","Shivamogga","Tumakuru",
        "Udupi","Uttara Kannada","Vijayanagara","Vijayapura","Yadgir"
    },

    ["Kerala"] = new List<string>
    {
        "Alappuzha","Ernakulam","Idukki","Kannur","Kasaragod","Kollam",
        "Kottayam","Kozhikode","Malappuram","Palakkad","Pathanamthitta",
        "Thiruvananthapuram","Thrissur","Wayanad"
    },

    ["Madhya Pradesh"] = new List<string>
    {
        "Agar Malwa","Alirajpur","Anuppur","Ashoknagar","Balaghat",
        "Barwani","Betul","Bhind","Bhopal","Burhanpur","Chhindwara",
        "Damoh","Datia","Dewas","Dhar","Dindori","Guna","Gwalior",
        "Harda","Hoshangabad","Indore","Jabalpur","Jhabua","Katni",
        "Khandwa","Khargone","Mandla","Mandsaur","Morena",
        "Narsinghpur","Neemuch","Panna","Raisen","Rajgarh","Ratlam",
        "Rewa","Sagar","Satna","Sehore","Seoni","Shahdol","Shajapur",
        "Sheopur","Shivpuri","Sidhi","Singrauli","Tikamgarh","Ujjain",
        "Umaria","Vidisha"
    },

    ["Maharashtra"] = new List<string>
    {
        "Ahilyanagar","Akola","Amravati","Beed","Bhandara","Buldhana",
        "Chandrapur","Chhatrapati Sambhajinagar","Dhule","Gadchiroli",
        "Gondia","Hingoli","Jalgaon","Jalna","Kolhapur","Latur",
        "Mumbai City","Mumbai Suburban","Nagpur","Nanded","Nandurbar",
        "Nashik","Dharashiv","Palghar","Parbhani","Pune","Raigad",
        "Ratnagiri","Sangli","Satara","Sindhudurg","Solapur","Thane",
        "Wardha","Washim","Yavatmal"
    },

    ["Manipur"] = new List<string>
    {
        "Bishnupur","Chandel","Churachandpur","Imphal East","Imphal West",
        "Jiribam","Kakching","Kamjong","Kangpokpi","Noney","Pherzawl",
        "Senapati","Tamenglong","Tengnoupal","Thoubal","Ukhrul"
    },

    ["Meghalaya"] = new List<string>
    {
        "East Garo Hills","East Jaintia Hills","East Khasi Hills",
        "North Garo Hills","Ri Bhoi","South Garo Hills",
        "South West Garo Hills","South West Khasi Hills","West Garo Hills",
        "West Jaintia Hills","West Khasi Hills"
    },

    ["Mizoram"] = new List<string>
    {
        "Aizawl","Champhai","Hnahthial","Khawzawl","Kolasib","Lawngtlai",
        "Lunglei","Mamit","Saiha","Saitual","Serchhip"
    },

    ["Nagaland"] = new List<string>
    {
        "Chumoukedima","Dimapur","Kiphire","Kohima","Longleng",
        "Mokokchung","Mon","Noklak","Peren","Phek","Shamator",
        "Tuensang","Wokha","Zunheboto"
    },

    ["Odisha"] = new List<string>
    {
        "Angul","Balangir","Balasore","Bargarh","Bhadrak","Boudh",
        "Cuttack","Deogarh","Dhenkanal","Gajapati","Ganjam",
        "Jagatsinghpur","Jajpur","Jharsuguda","Kalahandi","Kandhamal",
        "Kendrapara","Kendujhar","Khordha","Koraput","Malkangiri",
        "Mayurbhanj","Nabarangpur","Nayagarh","Nuapada","Puri",
        "Rayagada","Sambalpur","Subarnapur","Sundargarh"
    },

    ["Punjab"] = new List<string>
    {
        "Amritsar","Barnala","Bathinda","Faridkot","Fatehgarh Sahib",
        "Fazilka","Ferozepur","Gurdaspur","Hoshiarpur","Jalandhar",
        "Kapurthala","Ludhiana","Malerkotla","Mansa","Moga","Mohali",
        "Muktsar","Pathankot","Patiala","Rupnagar","Sangrur",
        "Shaheed Bhagat Singh Nagar","Tarn Taran"
    },

    ["Rajasthan"] = new List<string>
    {
        "Ajmer","Alwar","Banswara","Baran","Barmer","Bharatpur",
        "Bhilwara","Bikaner","Bundi","Chittorgarh","Churu","Dausa",
        "Dholpur","Dungarpur","Hanumangarh","Jaipur","Jaisalmer",
        "Jalore","Jhalawar","Jhunjhunu","Jodhpur","Karauli","Kota",
        "Nagaur","Pali","Pratapgarh","Rajsamand","Sawai Madhopur",
        "Sikar","Sirohi","Sri Ganganagar","Tonk","Udaipur"
    },

    ["Sikkim"] = new List<string>
    {
        "East Sikkim","North Sikkim","South Sikkim","West Sikkim"
    },

    ["Telangana"] = new List<string>
    {
        "Adilabad","Bhadradri Kothagudem","Hyderabad","Jagtial","Jangaon",
        "Jayashankar Bhupalpally","Jogulamba Gadwal","Kamareddy",
        "Karimnagar","Khammam","Kumuram Bheem Asifabad","Mahabubabad",
        "Mahabubnagar","Mancherial","Medak","Medchal–Malkajgiri","Mulugu",
        "Nagarkurnool","Nalgonda","Narayanpet","Nirmal","Nizamabad",
        "Peddapalli","Rajanna Sircilla","Rangareddy","Sangareddy",
        "Siddipet","Suryapet","Vikarabad","Wanaparthy","Warangal",
        "Yadadri Bhuvanagiri"
    },

    ["Tripura"] = new List<string>
    {
        "Dhalai","Gomati","Khowai","North Tripura","Sepahijala",
        "South Tripura","Unakoti","West Tripura"
    },

    ["Uttar Pradesh"] = new List<string>
    {
        "Agra","Aligarh","Ambedkar Nagar","Amethi","Amroha","Auraiya",
        "Ayodhya","Azamgarh","Baghpat","Bahraich","Ballia","Balrampur",
        "Banda","Barabanki","Bareilly","Basti","Bhadohi","Bijnor",
        "Budaun","Bulandshahr","Chandauli","Chitrakoot","Deoria",
        "Etah","Etawah","Farrukhabad","Fatehpur","Firozabad",
        "Gautam Buddha Nagar","Ghaziabad","Ghazipur","Gonda","Gorakhpur",
        "Hamirpur","Hapur","Hardoi","Hathras","Jalaun","Jaunpur",
        "Jhansi","Kannauj","Kanpur Dehat","Kanpur Nagar","Kasganj",
        "Kaushambi","Kushinagar","Lakhimpur Kheri","Lalitpur","Lucknow",
        "Maharajganj","Mahoba","Mainpuri","Mathura","Mau","Meerut",
        "Mirzapur","Moradabad","Muzaffarnagar","Pilibhit","Pratapgarh",
        "Prayagraj","Raebareli","Rampur","Saharanpur","Sambhal",
        "Sant Kabir Nagar","Shahjahanpur","Shamli","Shravasti",
        "Siddharthnagar","Sitapur","Sonbhadra","Sultanpur","Unnao","Varanasi"
    },

    ["Uttarakhand"] = new List<string>
    {
        "Almora","Bageshwar","Chamoli","Champawat","Dehradun","Haridwar",
        "Nainital","Pauri Garhwal","Pithoragarh","Rudraprayag",
        "Tehri Garhwal","Udham Singh Nagar","Uttarkashi"
    },

    ["West Bengal"] = new List<string>
    {
        "Alipurduar","Bankura","Birbhum","Cooch Behar",
        "Dakshin Dinajpur","Darjeeling","Hooghly","Howrah","Jalpaiguri",
        "Jhargram","Kalimpong","Kolkata","Malda","Murshidabad","Nadia",
        "North 24 Parganas","Paschim Bardhaman","Paschim Medinipur",
        "Purba Bardhaman","Purba Medinipur","Purulia","South 24 Parganas",
        "Uttar Dinajpur"
    },

    // ---------------- UNION TERRITORIES ----------------

    ["Delhi"] = new List<string>
    {
        "Central Delhi","East Delhi","New Delhi","North Delhi",
        "North East Delhi","North West Delhi","Shahdara","South Delhi",
        "South East Delhi","South West Delhi","West Delhi"
    },

    ["Jammu and Kashmir"] = new List<string>
    {
        "Anantnag","Bandipora","Baramulla","Budgam","Doda","Ganderbal",
        "Jammu","Kathua","Kishtwar","Kulgam","Kupwara","Poonch",
        "Pulwama","Rajouri","Ramban","Reasi","Samba","Shopian",
        "Srinagar","Udhampur"
    },

    ["Ladakh"] = new List<string> { "Kargil","Leh" },

    ["Puducherry"] = new List<string>
    {
        "Karaikal","Mahe","Puducherry","Yanam"
    },

    ["Chandigarh"] = new List<string> { "Chandigarh" },

    ["Andaman and Nicobar Islands"] = new List<string>
    {
        "Nicobar","North and Middle Andaman","South Andaman"
    },

    ["Dadra and Nagar Haveli and Daman and Diu"] = new List<string>
    {
        "Dadra and Nagar Haveli","Daman","Diu"
    },

    ["Lakshadweep"] = new List<string> { "Lakshadweep" }
};


        public static List<string> GetStates() => StateDistricts.Keys.OrderBy(s => s).ToList();

        public static List<string> GetDistricts(string state)
        {
            if (string.IsNullOrEmpty(state) || !StateDistricts.ContainsKey(state))
                return new List<string>();
            return StateDistricts[state];
        }
    }
}
