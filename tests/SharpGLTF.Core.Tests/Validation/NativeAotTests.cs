using System;
using System.Linq;
using System.Text.Json.Nodes;

using NUnit.Framework;

using SharpGLTF.Schema2;

namespace SharpGLTF.Validation
{
    /// <summary>
    /// What NativeAOT and trimming depend on: an error names its object without reflection, and JSON the library does not know survives a round trip without the library asking for all of System.Text.Json.
    /// </summary>
    [Category("Toolkit")]
    public class NativeAotTests
    {
        [Test]
        public void AnErrorNamesItsObjectByIndex()
        {
            var model = ModelRoot.CreateModel();
            model.CreateLogicalNode();
            var node = model.CreateLogicalNode();
            var mesh = model.CreateMesh();
            mesh.CreatePrimitive();
            var primitive = mesh.CreatePrimitive();

            // a child of the root, a child of another object, and an object that is nobody's child
            Assert.That(new SemanticException(node, "failed").Message, Does.StartWith("Node[1] failed"));
            Assert.That(new SemanticException(primitive, "failed").Message, Does.StartWith("MeshPrimitive[1] failed"));
            Assert.That(new SemanticException(model, "failed").Message, Does.StartWith("ModelRoot failed"));
        }

        [Test]
        public void UnknownExtensionsAndExtrasRoundTrip()
        {
            const string unknown = "{\"a\":1,\"b\":[true,null,2.5,\"x\"],\"c\":{\"deep\":[[1],{}]}}";
            const string extras = "{\"note\":\"kept\",\"list\":[1,2.5,\"x\",{\"deep\":true}]}";
            var gltf = "{\"asset\":{\"version\":\"2.0\"},\"extensionsUsed\":[\"EXT_made_up\"],\"nodes\":[{\"extras\":" + extras + ",\"extensions\":{\"EXT_made_up\":" + unknown + "}}]}";

            var context = ReadContext.CreateFromDictionary(null);
            var model = context.ReadTextSchema2(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(gltf)));

            Assert.That(model.LogicalNodes[0].Extras.ToJsonString(), Is.EqualTo(extras));

            var written = JsonNode.Parse(model.GetJsonPreview())["nodes"][0];
            Assert.That(JsonNode.DeepEquals(written["extensions"]["EXT_made_up"], JsonNode.Parse(unknown)), written.ToJsonString());
            Assert.That(JsonNode.DeepEquals(written["extras"], JsonNode.Parse(extras)), written.ToJsonString());
        }
    }
}
