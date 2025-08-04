using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2
{
    internal class Program
    {
        // Method to create matrices (type 2) for training and testing
        public static List<int[,]> Create_Matirces_2()
        {
            List<int[,]> matrices_2 = new List<int[,]>();

            int[,] matrix;

            // Loop to create 3 sets of matrices (each having 4 different variations)
            for (int i = 0; i < 3; i++)
            {
                for (global::System.Int32 j = 0; j < 4; j++)
                {
                    matrix = new int[5, 5];
                    // Populate matrix based on row and column conditions
                    for (global::System.Int32 row = 0; row < 5; row++)
                    {
                        for (global::System.Int32 column = i; column < 5; column++)
                        {
                            // Logic for determining the values for each matrix based on index values (i, j, row, column)
                            if (j == 0 && row != 1 && row != 3)
                            {
                                matrix[row, column] = 1;
                            }
                            else if (j == 0 && (row == 1 || row == 3))
                            {
                                if (column == 4 && row == 1)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (column == i && row == 3)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 1 && row != 1 && row != 3)
                            {
                                if (row == 0 && column > i)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row != 0)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 1 && (row == 1 || row == 3))
                            {
                                if (row == 1 && column == 4)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row == 3 && column == i)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 2 && row != 1 && row != 3)
                            {
                                if (row == 4 && column < 4)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row != 4)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 2 && (row == 1 || row == 3))
                            {
                                if (row == 1 && column == 4)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row == 3 && column == i)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 3 && row != 1 && row != 3)
                            {
                                if (row == 0 && column > i)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row == 4 && column < 4)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row == 2)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                            else if (j == 3 && (row == 1 || row == 3))
                            {
                                if (row == 3 && column == i)
                                {
                                    matrix[row, column] = 1;
                                }
                                else if (row == 1 && column == 4)
                                {
                                    matrix[row, column] = 1;
                                }
                            }
                        }
                    }
                    matrices_2.Add(matrix);  // Add the matrix to the list
                }
            }

            // Creating one more matrix after the loop ends
            matrix = new int[5, 5];

            // Populate matrix based on conditions
            for (int i = 0; i < 5; i++)
            {
                for (global::System.Int32 j = 0; j < 5; j++)
                {
                    if ((i == 0 || i == 2 || i == 4) && j < 4 && j > 0)
                    {
                        matrix[i, j] = 1;
                    }
                    else if (i == 1 && j == 3)
                    {
                        matrix[i, j] = 1;
                    }
                    else if (i == 3 && j == 1)
                    {
                        matrix[i, j] = 1;
                    }
                }
            }
            matrices_2.Add(matrix);  // Add the last matrix

            return matrices_2;
        }

        // Method to create matrices (type 1) for training and testing
        public static List<int[,]> Create_Matrices_1()
        {
            List<int[,]> matrices_1 = new List<int[,]>();

            // Loop to create 3 sets of matrices (each having 4 variations)
            for (int i = 2; i >= 0; i--)
            {
                for (global::System.Int32 j = 0; j < 4; j++)
                {
                    int[,] matrix = new int[5, 5];

                    // Populate matrix based on index values
                    if (i == 2)
                    {
                        matrix[1, 1] = 1;
                        matrix[i, 0] = 1;
                    }
                    if (i == 1)
                    {
                        matrix[1, 1] = 1;
                    }

                    // Populate the matrix with 1's at specific positions
                    for (global::System.Int32 row = 0; row < 5; row++)
                    {
                        for (global::System.Int32 column = 0; column < 5; column++)
                        {
                            if (column == 2)
                            {
                                matrix[row, column] = 1;
                            }

                            if (j == 0 && row == 4)
                            {
                                matrix[row, column] = 1;
                            }
                            else if (j == 1 && row == 4 && column >= 1)
                            {
                                matrix[row, column] = 1;
                            }
                            else if (j == 2 && row == 4 && column < 4)
                            {
                                matrix[row, column] = 1;
                            }
                            else if (j == 3 && row == 4 && column > 0 && column < 4)
                            {
                                matrix[row, column] = 1;
                            }
                        }
                    }
                    matrices_1.Add(matrix);  // Add the matrix to the list
                }
            }

            // Creating one more matrix after the loop ends
            int[,] matrix_ = new int[5, 5];
            for (int i = 0; i < 5; i++)
            {
                for (global::System.Int32 j = 0; j < 5; j++)
                {
                    if (j == 2 || (i == 1 && j == 1))
                    {
                        matrix_[i, j] = 1;
                    }
                }
            }
            matrices_1.Add(matrix_);  // Add the last matrix

            return matrices_1;
        }

        // Method to print matrices to the console
        public static void Print_matrices(List<int[,]> matrices)
        {
            for (int i = 0; i < matrices.Count; i++)
            {
                for (global::System.Int32 j = 0; j < 5; j++)
                {
                    for (global::System.Int32 k = 0; k < 5; k++)
                    {
                        Console.Write(matrices[i][j, k] + " ");  // Print each element in the matrix
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("-------------------------------------------");  // Separator between matrices
            }
        }

        // Neural Network class
        public class Neural_Network
        {
            private Neuron N1;  // First neuron
            private Neuron N2;  // Second neuron

            public Neural_Network()
            {
                N1 = new Neuron();  // Initialize the first neuron
                N2 = new Neuron();  // Initialize the second neuron
            }

            // Train the first neuron with a given learning rate
            public void Train_1(double learning_rate)
            {
                if (N1.CalculateValue() > 1.0)
                {
                    N1.Decrease_weights(learning_rate);  // Decrease weights if output is greater than 1.0
                }
                else if (N1.CalculateValue() < 0.7)
                {
                    N1.Increase_weights(learning_rate);  // Increase weights if output is less than 0.7
                }

                if (N2.CalculateValue() > 0.4)
                {
                    N2.Decrease_weights(learning_rate);  // Decrease weights if output is greater than 0.4
                }
                else if (N2.CalculateValue() < 0.0)
                {
                    N2.Increase_weights(learning_rate);  // Increase weights if output is less than 0.0
                }
            }

            // Method to set inputs for both neurons
            public void Set_inputs(int[,] inputs)
            {
                N1.Inputs = inputs;  // Set inputs for the first neuron
                N2.Inputs = inputs;  // Set inputs for the second neuron
            }

            // Calculate the output of the first neuron
            public double Calculate_output_1()
            {
                return N1.CalculateValue();  // Return the output of the first neuron
            }

            // Calculate the output of the second neuron
            public double Calculate_output_2()
            {
                return N2.CalculateValue();  // Return the output of the second neuron
            }

            // Train the second neuron with a given learning rate
            public void Train_2(double learning_rate)
            {
                if (N2.CalculateValue() > 1.0)
                {
                    N2.Decrease_weights(learning_rate);  // Decrease weights if output is greater than 1.0
                }
                else if (N2.CalculateValue() < 0.7)
                {
                    N2.Increase_weights(learning_rate);  // Increase weights if output is less than 0.7
                }

                if (N1.CalculateValue() > 0.4)
                {
                    N1.Decrease_weights(learning_rate);  // Decrease weights if output is greater than 0.4
                }
                else if (N1.CalculateValue() < 0.0)
                {
                    N1.Increase_weights(learning_rate);  // Increase weights if output is less than 0.0
                }
            }
        }

        // Neuron class
        public class Neuron
        {
            private Random random;  // Random number generator for weight initialization
            private int[,] inputs;  // Inputs for the neuron
            private double[,] weights;  // Weights for the neuron

            // Constructor to initialize the neuron and its weights
            public Neuron()
            {
                random = new Random(60);  // Initialize random number generator
                weights = new double[5, 5];  // Initialize a 5x5 weight matrix

                // Randomly initialize weights
                for (int i = 0; i < 5; i++)
                {
                    for (global::System.Int32 j = 0; j < 5; j++)
                    {
                        weights[i, j] = random.NextDouble();  // Assign random values between 0 and 1
                    }
                }
            }

            // Property to get or set inputs for the neuron
            public int[,] Inputs
            {
                get { return inputs; }  // Return the current input values
                set { inputs = value; } // Set new input values
            }

            // Method to calculate the output of the neuron based on inputs and weights
            public double CalculateValue()
            {
                double outputs = 0.0;

                // Multiply inputs by weights and sum the result
                for (int i = 0; i < 5; i++)
                {
                    for (global::System.Int32 j = 0; j < 5; j++)
                    {
                        outputs += this.inputs[i, j] * this.weights[i, j];
                    }
                }
                return outputs;  // Return the final output value
            }

            // Method to decrease weights by a learning rate
            public void Decrease_weights(double learning_rate)
            {
                // Decrease each weight by learning_rate * input_value
                for (int i = 0; i < 5; i++)
                {
                    for (global::System.Int32 j = 0; j < 5; j++)
                    {
                        weights[i, j] -= (learning_rate * inputs[i, j]);
                    }
                }
            }

            // Method to increase weights by a learning rate
            public void Increase_weights(double learning_rate)
            {
                // Increase each weight by learning_rate * input_value
                for (int i = 0; i < 5; i++)
                {
                    for (global::System.Int32 j = 0; j < 5; j++)
                    {
                        weights[i, j] = weights[i, j] + (learning_rate * inputs[i, j]);
                    }
                }
            }
        }

            // Main entry point of the program
            static void Main(string[] args)
            {
            // Create matrices of type 1 and type 2
            List<int[,]> matrix_2 = Create_Matirces_2();
            List<int[,]> matrix_1 = Create_Matrices_1();

            double[,] Value_Table = new double[20, 3];
            double[,] Value_Table_1 = new double[6, 3];
            double learning_rate = 0.03;  // Initial learning rate
            double accuracy = 0;          // Accuracy variable
            int Epoch = 40;               // Number of epochs
            int True_Predicted_1 = 0;
            int True_Predicted_2 = 0;// Number of correct predictions
            Neural_Network Neurons = new Neural_Network(); // Create a neural network instance

            // Training loop for matrix_1 and matrix_2
            for (global::System.Int32 j = 0; j < matrix_1.Count - 3; j++)
            {
                Neurons.Set_inputs(matrix_1[j]);  // Set inputs for the first matrix
                for (int i = 0; i < Epoch; i++)
                {
                    Neurons.Train_1(learning_rate);  // Train the first neuron
                }
                Neurons.Set_inputs(matrix_2[j]);  // Set inputs for the second matrix
                for (int i = 0; i < Epoch; i++)
                {
                    Neurons.Train_2(learning_rate);  // Train the second neuron
                }
            }

            Console.WriteLine("------------------------------------------------------------");
            int a = 10;
            // Calculate output values and store them in the value table
            for (global::System.Int32 j = 0; j < matrix_1.Count - 3; j++)
            {
                Neurons.Set_inputs(matrix_1[j]);
                Value_Table[j, 0] = 1;  // Expected value
                Value_Table[j, 1] = Neurons.Calculate_output_1();
                Value_Table[j, 2] = Neurons.Calculate_output_2();// Calculated output


                // Count correct predictions based on output range
                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.1 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }
                
                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }

                Neurons.Set_inputs(matrix_2[j]);
                Value_Table[a, 0] = 1;  // Expected value
                Value_Table[a, 1] = Neurons.Calculate_output_1();
                Value_Table[a++, 2] = Neurons.Calculate_output_2();// Calculated output
                // Count correct predictions based on output range
                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.1 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }

                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }

            }

            // Display the results
            Console.WriteLine("learning_rate = " + learning_rate + "  " + "epoch = " + Epoch);
            Console.WriteLine("         expected value     Calculated value(N1)        Calculated value(N2)");

            // Print the value table
            for (int i = 0; i < 20; i++)
            {
                if (i < 10)
                {
                    Console.Write("1 Matris: ");
                }
                else
                {
                    Console.Write("2 Matris: ");
                }
                for (global::System.Int32 j = 0; j < 3; j++)
                {
                    Console.Write(Value_Table[i, j] + "               ");
                }
                Console.WriteLine();
            }

            // Print the number of correct predictions
            Console.WriteLine("True_Predicted_1 = " + True_Predicted_1);
            Console.WriteLine("True_Predicted_2 = " + True_Predicted_2);

            // Calculate and print accuracy
            accuracy = (True_Predicted_1 + True_Predicted_2) / (double)(matrix_1.Count + matrix_2.Count - 6);
            Console.WriteLine("accuracy = " + accuracy);

            // Adjust epoch and repeat the training process with new learning rate
            Epoch = 80;
            True_Predicted_1 = 0;
            True_Predicted_2 = 0;
            a = 10; 

            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("first used learning_rate = " + learning_rate + "  " + "epoch = " + Epoch);
            Console.WriteLine("         expected value     Calculated value(N1)        Calculated value(N2)");

            Neurons = new Neural_Network();  // Reinitialize the neural network

            // Train with updated parameters
            for (global::System.Int32 j = 0; j < matrix_1.Count - 3; j++)
            {
                Neurons.Set_inputs(matrix_1[j]);
                for (int i = 0; i < Epoch; i++)
                {
                    Neurons.Train_1(learning_rate);
                }
                Neurons.Set_inputs(matrix_2[j]);
                for (int i = 0; i < Epoch; i++)
                {
                    Neurons.Train_2(learning_rate);
                }
                learning_rate *= accuracy; // Reduce the learning rate by the accuracy rate
            }

            // Calculate output values and store them in the value table for matrix_1 and matrix_2
            for (global::System.Int32 j = 0; j < matrix_1.Count - 3; j++)
            {
                Neurons.Set_inputs(matrix_1[j]);
                Value_Table[j, 0] = 1;
                Value_Table[j, 1] = Neurons.Calculate_output_1();
                Value_Table[j, 2] = Neurons.Calculate_output_2();
                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.15 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }
                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }

                Neurons.Set_inputs(matrix_2[j]);
                Value_Table[a, 0] = 1;
                Value_Table[a, 1] = Neurons.Calculate_output_1();
                Value_Table[a++, 2] = Neurons.Calculate_output_2();
                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.15 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }
                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }

            }
            // Display results after second training phase
            for (int i = 0; i < 20; i++)
            {
                if (i < 10)
                {
                    Console.Write("1 Matris: ");
                }
                else
                {
                    Console.Write("2 Matris: ");
                }
                for (global::System.Int32 j = 0; j < 3; j++)
                {
                    Console.Write(Value_Table[i, j] + "               ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("latest learning_rate = " + learning_rate);
            Console.WriteLine("True_Predicted_1 = " + True_Predicted_1);
            Console.WriteLine("True_Predicted_2 = " + True_Predicted_2);
            accuracy = (True_Predicted_1 + True_Predicted_2) / (double)(matrix_1.Count + matrix_2.Count - 6);
            Console.WriteLine("accuracy = " + accuracy);

            Console.WriteLine("------------------------------------------------------------");

            // Final predictions
            True_Predicted_1 = 0;
            True_Predicted_2 = 0;
            a = 3;
            int index = 0;
            for (global::System.Int32 j = matrix_1.Count - 3; j < matrix_1.Count; j++)
            {
                Neurons.Set_inputs(matrix_1[j]);

                Value_Table_1[index, 0] = 1;
                Value_Table_1[index, 1] = Neurons.Calculate_output_1();
                Value_Table_1[index++, 2] = Neurons.Calculate_output_2();

                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.15 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }
                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }

                Neurons.Set_inputs(matrix_2[j]);

                Value_Table_1[a, 0] = 1;
                Value_Table_1[a, 1] = Neurons.Calculate_output_1();
                Value_Table_1[a++, 2] = Neurons.Calculate_output_2();

                if (Neurons.Calculate_output_1() > 0.65 && Neurons.Calculate_output_1() < 1.15 && Neurons.Calculate_output_2() < 0.5 && Neurons.Calculate_output_2() > -0.2)
                {
                    True_Predicted_1++;
                }
                if (Neurons.Calculate_output_2() > 0.65 && Neurons.Calculate_output_2() < 1.15 && Neurons.Calculate_output_1() < 0.5 && Neurons.Calculate_output_1() > -0.2)
                {
                    True_Predicted_2++;
                }
            }

            // Print final predictions
            Console.WriteLine("         expected value     Calculated value(N1)        Calculated value(N2)");
            for (int i = 0; i < 6; i++)
            {
                if (i < 3)
                {
                    Console.Write("1 Matris: ");
                }
                else
                {
                    Console.Write("2 Matris: ");
                }
                for (global::System.Int32 j = 0; j < 3; j++)
                {
                    Console.Write(Value_Table_1[i, j] + "               ");
                }
                Console.WriteLine();
            }

            // Display final result
            Console.WriteLine("True_Predicted_1 = " + True_Predicted_1);
            Console.WriteLine("True_Predicted_2 = " + True_Predicted_2);
            }
    }
}