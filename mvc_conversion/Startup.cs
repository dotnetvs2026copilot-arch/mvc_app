using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(mvc_conversion.Startup))]
namespace mvc_conversion
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
