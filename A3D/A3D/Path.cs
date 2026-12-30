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
using System.Collections.ObjectModel;
using System.Text;

namespace A3D
{
    public enum PathComponentType
    {
        File,
        Directory
    }

    public class PathComponent
    {
        public PathComponentType Type { get; private set; }
        public string Name { get; private set; }

        public PathComponent(PathComponentType type, string name)
        {
            Type = type;
            Name = name;
        }
    }

    public class Path
    {
        const char c_DirDelimeter = '/';

        public bool IsPathToFile { get; private set; }
        public bool IsAbsolute { get; private set; }
        public ObservableCollection<PathComponent> Components { get; private set; }

        public Path (string path)
	    {
            string[] componentStrings = path.Split(new char[] {c_DirDelimeter});

            Components = new ObservableCollection<PathComponent>();

            if (path[0] == c_DirDelimeter)
            {
                IsAbsolute = true;
            }
            else
            {
                IsAbsolute = false;
            }

            IsPathToFile = true;

            // This is a path to a directory
            if (path[path.Length - 1] == c_DirDelimeter)
            {
                IsPathToFile = false;
            }

            for (int i=0; i < componentStrings.Length; i++)
            {
                string componentString = componentStrings[i];

                if (i != componentStrings.Length - 1)
                {
                    Components.Add(new PathComponent(PathComponentType.Directory, componentString));
                }
                else
                {
                    if (IsPathToFile == true)
                    {
                        Components.Add(new PathComponent(PathComponentType.File, componentString));
                    }
                    else
                    {
                        Components.Add(new PathComponent(PathComponentType.Directory, componentString));
                    }
                }
            }
	    }

        internal Path()
        {
            Components = new ObservableCollection<PathComponent>();
        }

        internal Path(Path path)
        {
            Components = new ObservableCollection<PathComponent>(path.Components);
        }

        public Path ContainingDirectory
        {
            get
            {
                Path returnPath = new Path();

                if (Components.Count <= 1)
                {
                    throw new Exception("No containing directory");
                }
                else
                {
                    for (int i = 0; i < Components.Count - 1; i++)
                    {
                        returnPath.Components.Add(Components[i]);
                    }
                }

                return returnPath;
            }
        }

        /// <summary>
        /// Compose a path to a file from a initial directory path
        /// </summary>
        /// <param name="directoryPath">Path to a directory.</param>
        /// <param name="relativePathToFile">Path to a file.</param>
        /// <returns></returns>
        public static Path Compose(Path directoryPath, Path relativePathToFile)
        {
            Path returnPath = new Path(directoryPath);

            if (directoryPath.Components[directoryPath.Components.Count - 1].Type == PathComponentType.File)
            {
                throw new Exception("directoryPath argument must be a path to a directory");
            }

            if (relativePathToFile.Components[relativePathToFile.Components.Count - 1].Type != PathComponentType.File)
            {
                throw new Exception("relativePathToFile argument must be a path to a directory");
            }

            foreach (PathComponent relativeComponent in relativePathToFile.Components)
            {
                if (relativeComponent.Type == PathComponentType.File)
                {
                    returnPath.Components.Add(relativeComponent);
                    break;
                }
                else if (relativeComponent.Type == PathComponentType.Directory)
                {
                    //TODO: We should validate that the paths are compatible
                    if (relativeComponent.Name == ".")
                    {
                        continue;
                    }
                    else if (relativeComponent.Name == "..")
                    {
                        returnPath.Components.RemoveAt(returnPath.Components.Count - 1);
                    }
                    else
                    {
                        returnPath.Components.Add(relativeComponent);
                    }
                }
            }

            return returnPath;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            if (IsAbsolute)
            {
                sb.Append("/");
            }

            foreach (PathComponent component in Components)
            {
                sb.Append(component.Name);

                if (component.Type == PathComponentType.Directory)
                {
                    sb.Append("/");
                }
            }

            return sb.ToString();
        }
    }
}
