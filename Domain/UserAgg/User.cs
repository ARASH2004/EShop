using Domain.Shared;
using Domain.Shared.Enums;
using Domain.Shared.Exceptions;
using Domain.UserAgg.Events;
using Domain.UserAgg.Service;
using Domain.UserAgg.ValueObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg;

public class User:AggregateRoot
{
    public string UserName { get;private set; }
    public string Password { get; private set; }
    public UserRole Role { get; private set; }
    public Contact ContactInfo { get; private set; }
    public PersonalInfo PersonalInfo { get; private set; }
    public List<UserAddress> UserAddresses = new List<UserAddress>();
    private readonly IUserServicesRepo _UserServices;

    public User(UserRole Role,string UserName , string Pass , string FirstName, string FamilyName, bool Gender 
        , string Email, string PhoneNumber, IUserServicesRepo userServices)
    {
        
        ContactInfoGuard(Email,PhoneNumber);
        this.Role = Role;
        this.UserName = UserName;
        this.Password = Pass;
        this._UserServices = userServices;
        ContactInfo = new Contact(Email, PhoneNumber);
        PersonalInfo = new PersonalInfo(FirstName,FamilyName,Gender);
    }
   
                           
                                           // Guards //

    public void ContactInfoGuard ( string Email, string PhoneNumber)
    {
        NullOrEmptyDomainDataException.CheckString(Email , nameof(Email));
        NullOrEmptyDomainDataException.CheckString(PhoneNumber , nameof(PhoneNumber));
        if (PhoneNumber.Length != 11)
        {
            throw new InvalidDomainDataExeption("Mobile Number Is Invalid");
        }
        if (EmailValidation.IsValidEmail(Email).Equals(false)) 
        {
            throw new InvalidDomainDataExeption("Email Is Invalid");
        }

        if (Email!=ContactInfo.Email &&_UserServices.IsEmailExist(Email)) 
        {
            throw new InvalidDomainDataExeption("Email Is existed");
        }
        if(PhoneNumber != ContactInfo.PhoneNumber &&_UserServices.IsPhoneNumberExist(PhoneNumber)) 
        {
            throw new InvalidDomainDataExeption("Email Is existed");
        }

    }
    public void AddressGuard(string State, string PostalCode, string CityAddress)
    {
        NullOrEmptyDomainDataException.CheckString (State , nameof(State));
        NullOrEmptyDomainDataException.CheckString(PostalCode , nameof(PostalCode));
        NullOrEmptyDomainDataException.CheckString(CityAddress , nameof(CityAddress));
        if(PostalCode.Length != 10)
        {
            throw new ArgumentOutOfRangeException("postal code must be 10 digit");
        }
    }                                         
                                 
                                           //Events//

    public void EditUserContacrInfo(string Email, string PhoneNumber)
    {
        ContactInfoGuard(Email, PhoneNumber);
        this.ContactInfo = new Contact(Email, PhoneNumber);
    }
    public void EditUserPersonalInfo(string FirstName, string FamilyName, bool Gender)
    {
        this.PersonalInfo = new PersonalInfo(FirstName, FamilyName, Gender);
    }                                           
    public void AddAdress(string State, string PostalCode, string CityAddress) 
    {
        AddressGuard(State, PostalCode, CityAddress);
        if (_UserServices.IsAddressExist(State, CityAddress, PostalCode)) 
        {
            throw new InvalidDomainDataExeption("this Address Existed For This User"); 
        }
        BaseDomainEvent Address = new AddAddressEvent(this, State,CityAddress,PostalCode);
        AddDomainEvent(Address);
    }
    public void RemoveAdress(Guid AddressId)
    {
        BaseDomainEvent RemoveAddress = new RemoveAddressEvent(this, AddressId);
        AddDomainEvent(RemoveAddress);
    }
    public void EditAdress(Guid AdressId , string State, string PostalCode) 
    {
        BaseDomainEvent UpdateAddress = new EditAdressEvent(this, AdressId, State, PostalCode);
        AddDomainEvent(UpdateAddress);
    }
    public void DeActiveAddresses(Guid CurentAddressId)
    {
       BaseDomainEvent DecativeAdresses = new DeactiveAddresses(this , CurentAddressId);  
       AddDomainEvent(DecativeAdresses);
    }
    public void ActiveAddress (Guid AddressId)
    {
        BaseDomainEvent ActiveAddress = new ActiveAddressEvent(this, AddressId);
        AddDomainEvent(ActiveAddress);
    }             
}
