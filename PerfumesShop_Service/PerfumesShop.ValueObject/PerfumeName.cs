using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class PerfumeName(string value) : ValueObject<string>(new PerfumeNameValidator(), value);