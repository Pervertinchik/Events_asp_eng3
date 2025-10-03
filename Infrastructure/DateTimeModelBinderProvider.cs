using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Events_asp_eng.Infrastructure
{
    public class DateTimeModelBinderProvider : IModelBinderProvider
    {

        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            // For SimpleTypeModelBinder object ILoggerFactory service is required
            // Get it from services
            ILoggerFactory loggerFactory = context.Services.GetRequiredService<ILoggerFactory>();
            IModelBinder binder = new DateTimeModelBinder(new SimpleTypeModelBinder(typeof(DateTime), loggerFactory));
            return context.Metadata.ModelType == typeof(DateTime) ? binder : null;
        }


    }
}
