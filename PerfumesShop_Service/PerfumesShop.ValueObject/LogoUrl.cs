using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class LogoUrl(string value) : ValueObject<string>(new LogoUrlValidator(), value);