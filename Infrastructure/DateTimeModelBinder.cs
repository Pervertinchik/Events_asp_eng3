
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Events_asp_eng.Infrastructure
{
    public class DateTimeModelBinder: IModelBinder
    {
        private readonly IModelBinder _binder;
        public DateTimeModelBinder(IModelBinder binder)
        {
            _binder = binder;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {

            var datePartValues = bindingContext.ValueProvider.GetValue("date_");
            var timePartValues = bindingContext.ValueProvider.GetValue("time_");

            // if no values found with these keys, call default model binder
            if (datePartValues == ValueProviderResult.None || timePartValues == ValueProviderResult.None)
                return _binder.BindModelAsync(bindingContext);

            // get values
            string? date = datePartValues.FirstValue;
            string? time = timePartValues.FirstValue;

            // Parse date and time
            DateTime.TryParse(date, out var parsedDateValue);
            DateTime.TryParse(time, out var parsedTimeValue);

            // Combine received values into one DateTime object
            var result = new DateTime(parsedDateValue.Year,
                                                        parsedDateValue.Month,
                                        parsedDateValue.Day,
                                        parsedTimeValue.Hour,
                                        parsedTimeValue.Minute,
                                        parsedTimeValue.Second);

            // set binding result
            bindingContext.Result = ModelBindingResult.Success(result);
            return Task.CompletedTask;



        }


    }
}
