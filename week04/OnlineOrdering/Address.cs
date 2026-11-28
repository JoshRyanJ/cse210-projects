using System;
using System.Security.Cryptography.X509Certificates;

public class Address
{
    private string _streetAddress;
    private string _city;
    private string _stateOrProvince;
    private string _country;

    public Address(string string Address, string city, string stateOrProvince, string _country)
    {
        _streetAddress = _streetAddress;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = _country;
    }

    public string GetStreetAddress()
    {
        return _streetAddress;
    }

    public void SetStreetAddress(string streetAddress)
    {
        _streetAddress = streetAddress;
    }

    public string GetCity()
    {
        return _city;
    }

    public void SetCity(string city)
    {
        _city = city;
    }

    public string GetStateOrProvince()
    {
        return _stateOrProvince;
    }

    public void SetStateOrProvince(string stateOrProvince)
    {
        _stateOrProvince = stateOrProvince;
    }

    public string GetCountry()
    {
        return _country;
    }

    public void SetCountry(string country)
    {
        _country = country;
    }

    public bool IsInUsa()
    {
        string normalizedCountry = _country.Trim().ToLower();
        return normalizedCountry == "usa" || normalizedCountry == "united states" || normalizedCountry == "united states of america";
    }

    public string FormatAddress()
    {
        return $"{_streetAddress}\n{_city}, {_stateOrProvince}\n{_country}";
    }
}
