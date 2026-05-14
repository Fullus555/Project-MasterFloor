using MasterFloor.Models;

namespace MasterFloor;

public static class MaterialCalculator
{
    public static int CalculateMaterial(
        int productTypeId,
        int materialTypeId,
        int productCount,
        double width,
        double length,
        List<ProductType> productTypes,
        List<MaterialType> materialTypes)
    {
        // Проверка входных данных
        if (productTypeId <= 0 ||
            materialTypeId <= 0 ||
            productCount <= 0 ||
            width <= 0 ||
            length <= 0)
        {
            return -1;
        }

        // Ищем тип продукции
        var productType =
            productTypes.FirstOrDefault(x =>
                x.IdProductType == productTypeId);

        // Ищем тип материала
        var materialType =
            materialTypes.FirstOrDefault(x =>
                x.IdMaterialType == materialTypeId);

        // Проверяем существование данных
        if (productType == null ||
            materialType == null)
        {
            return -1;
        }

        // Материал на одну единицу продукции
        double materialPerProduct =
            width *
            length *
            (double)productType.ProductTypeCoefficient;

        // Общее количество материала
        double totalMaterial =
            materialPerProduct *
            productCount;

        // Учёт процента брака
        totalMaterial +=
            totalMaterial *
            ((double)materialType
                .PercentageOfDefectiveMaterial / 100);

        // Округление вверх
        return (int)Math.Ceiling(totalMaterial);
    }
}