using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class Sku(string sku) : ValueObject<string>(new SkuValidator(), sku);