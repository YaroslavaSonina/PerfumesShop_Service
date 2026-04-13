using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class MainImageUrl(string value) : ValueObject<string>(new MainImageUrlValidator(), value);