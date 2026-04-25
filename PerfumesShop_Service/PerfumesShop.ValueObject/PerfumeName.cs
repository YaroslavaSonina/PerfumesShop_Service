using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class PerfumeName(string name) : ValueObject<string>(new PerfumeNameValidator(), name);