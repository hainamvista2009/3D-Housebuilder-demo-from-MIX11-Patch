using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace Pina.Core
{
    public static class SemanticType
    {
        public enum SemanticTypes
        {
            Binormal,
            Color,
            Continuity,
            Image,
            Input, /* sampler input */
            InTangent,
            Interpolation,
            InvBindMatrix,
            Joint,
            LinearSteps,
            MorphTarget,
            MorphWeight,
            Normal,
            Output,
            OutTangent,
            Position,
            Tangent,
            TexBinormal,
            TexCoord,
            TexTangent,
            UV,
            Vertex,
            Weight,
            Unknown
        }

        public static Dictionary<string, SemanticTypes> MapFromString = new Dictionary<string, SemanticTypes>() {
                { "BINORMAL"       , SemanticTypes.Binormal       },
                { "COLOR"          , SemanticTypes.Color          },
                { "CONTINUITY"     , SemanticTypes.Continuity     },
                { "IMAGE"          , SemanticTypes.Image          },
                { "INPUT"          , SemanticTypes.Input          },
                { "IN_TANGENT"     , SemanticTypes.InTangent      },
                { "INTERPOLATION"  , SemanticTypes.Interpolation  },
                { "INV_BIND_MATRIX", SemanticTypes.InvBindMatrix  },
                { "JOINT"          , SemanticTypes.Joint          },
                { "LINEAR_STEPS"   , SemanticTypes.LinearSteps    },
                { "MORPH_TARGET"   , SemanticTypes.MorphTarget    },
                { "MORPH_WEIGHT"   , SemanticTypes.MorphWeight    },
                { "NORMAL"         , SemanticTypes.Normal         },
                { "OUTPUT"         , SemanticTypes.Output         },
                { "OUT_TANGENT"    , SemanticTypes.OutTangent     },
                { "POSITION"       , SemanticTypes.Position       },
                { "TANGENT"        , SemanticTypes.Tangent        },
                { "TEXBINORMAL"    , SemanticTypes.TexBinormal    },
                { "TEXCOORD"       , SemanticTypes.TexCoord       },
                { "TEXTANGENT"     , SemanticTypes.TexTangent     },
                { "UV"             , SemanticTypes.UV             },
                { "VERTEX"         , SemanticTypes.Vertex         },
                { "WEIGHT"         , SemanticTypes.Weight         },
            };
    }
}
