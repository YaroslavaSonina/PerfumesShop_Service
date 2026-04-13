using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class Nickname(string value) : ValueObject<string>(new NicknameValidator(), value);