namespace CatLab.blockat;

public class Node
{
    public Matrix value = new Matrix(1 ,1){Content = [0]};
    public Block input;
    public HashSet<Block> output = new();
}