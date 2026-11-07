using Capfa.Generator;
using Capfa.Generator.Image.Option;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator.Image
{
    public interface ICaptchaImageOptionBuilder
    {
        CaptchaImageGeneratorOption Build();
    }
}
