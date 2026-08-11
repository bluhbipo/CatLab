namespace CatLab
{
    public struct Matrix
    {
        public int Rows {get; set;}
        public int Cols {get; set;}
        public Complex[] Content;
        private bool _isDiagonal = true;
        private Complex _diag = Complex.NULL;

        private Matrix(Complex diag)
        {
            _diag = diag;
        }
        public Matrix(int cols, int rows)
        {
            _isDiagonal = false;
            this.Rows = rows;
            this.Cols = cols;
            Content = new Complex[rows * cols];
        }
        public Matrix(Complex[] content)
        {
            _isDiagonal = false;
            this.Rows = content.Length;
            this.Cols = 1;
            this.Content = content;
        }

        public bool isSpecialDiagonal()
        {
            if (_isDiagonal) return true;
            if (_diag != Complex.NULL)
            {
                _isDiagonal = true;
                return true;
            }

            if (Cols == 0 || Rows == 0)
            {
                _isDiagonal = true;
                return true;
            }
            return false;
        }
        public static Matrix operator +(Matrix a, Matrix b)
        {
            b.isSpecialDiagonal();
            if (a.isSpecialDiagonal())
            {
                if (b.isSpecialDiagonal()) return a._diag + b._diag;
                if(!b.isSquare()) throw new ArgumentException("Cannot add diagonal matrix to nonsquare matrix");
                Matrix output1 = new Matrix(b.Cols, b.Rows);
                for (var i = 0; i < b.Cols*b.Cols; i++)
                {
                    output1.Content[i] = b.Content[i];
                    if (i % (b.Cols + 1) == 0) output1.Content[i] += a._diag;
                }
                return output1;
            }

            if (b.isSpecialDiagonal())
            {
                if(!a.isSquare()) throw new ArgumentException("Cannot add diagonal matrix to nonsquare matrix");
                Matrix output1 = new Matrix(a.Cols, a.Rows);
                for (var i = 0; i < a.Cols*a.Cols; i++)
                {
                    output1.Content[i] = a.Content[i];
                    if (i % (a.Cols + 1) == 0) output1.Content[i] += b._diag;
                }
                return output1;
            }
            
            if (a.Rows != b.Rows || a.Cols != b.Cols)
            {
                
                throw new ArgumentException("Matrix sizes do not match, trying to add a " + a.Rows + "x" + a.Cols + " to a " + b.Rows + "x" + b.Cols);
            }
            Matrix output = new Matrix(a.Cols, a.Rows);
            for (var i = 0; i < a.Cols * a.Rows; i++) output.Content[i]=a.Content[i] + b.Content[i];
            return output;
        }
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
            {
                throw new ArgumentException("Matrix sizes do not match");
            }
            Matrix output = new Matrix(a.Cols, a.Rows);
            for (var i = 0; i < a.Cols * a.Rows; i++)
            {
                output.Content[i]=a.Content[i] - b.Content[i];
            }
            return output;
        }
        public static Matrix operator -(Matrix m)
        {
            if (m._isDiagonal)
            {
                return new Matrix(-m._diag);
            }
            Matrix output = new Matrix(m.Cols, m.Rows);
            for (var i = 0; i < m.Cols * m.Rows; i++)
            {
                output.Content[i] = -m.Content[i];
            }
            return output;
        }

        public Matrix Transpose()
        {
            if (_isDiagonal)
            {
                return this;
            }
            Matrix output = new Matrix(Rows, Cols);
            
            for (var i = 0; i < Rows; i++)
            {
                for (var j = 0; j < Cols; j++)
                {
                    output.Content[j * Rows + i] = Content[i * Cols + j];
                }
            }

            return output;
        }

        public Matrix Dagger()
        {
            if (_isDiagonal)
                return new Matrix(_diag.conjugate());
            
            Matrix output = new Matrix(Rows, Cols);
            
            for (var i = 0; i < Rows; i++)
                for (var j = 0; j < Cols; j++)
                    output.Content[j * Rows + i] = Content[i * Cols + j].conjugate();
                
            return output;
        }

        public Boolean IsScalar()
        {
            return Rows == 1 && Rows == Cols;
        }

        public Boolean IsVector()
        {
            return !IsScalar() && Cols == 1;
        }

        public Boolean IsMatrix()
        {
            return !IsScalar() && !IsVector();
        }


        public Matrix swapRows(int row1, int row2)
        {
            if (row1 == row2) return this;
            Complex[] rowHolder = new Complex[Cols];
            Array.Copy(Content, row2*Cols, rowHolder, 0, Cols);
            Array.Copy(Content, row1*Cols, Content, row2*Cols, Cols);
            Array.Copy(rowHolder, 0, Content, row1*Cols, Cols);
            return this;
        }
        public Matrix scaleRow(int row, Complex scale)
        {
            
            Complex[] rowHolder = new Complex[Cols];
            Array.Copy(Content, row*Cols, rowHolder, 0, Cols);
            for (var i = row * Cols; i < (row + 1) * Cols; i++)
            {
                Content[i] *= scale;
            }
            return this;
        }
        public Matrix replaceRow(int row, Matrix srcMatrix, int srcrow)
        {
            
            Array.Copy(srcMatrix.Content, srcrow*Cols, this.Content, row*Cols, Cols);
            return this;
        }

        public Matrix inverse()
        {
            if (!isSquare())
                throw new ArithmeticException("cannot invert nonsquare matrix");

            int n = Rows;

            Matrix augment = new Matrix(n * 2, n);

            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    augment.Content[r * augment.Cols + c] = Content[r * n + c];
                }

                augment.Content[r * augment.Cols + (n + r)] = 1;
            }

            for (int pivot = 0; pivot < n; pivot++)
            {
                int pivotRow = pivot;

                for (int r = pivot + 1; r < n; r++)
                {
                    if (augment.Content[r * augment.Cols + pivot] != 0)
                    {
                        pivotRow = r;
                        break;
                    }
                }

                if (pivotRow != pivot)
                    augment.swapRows(pivot, pivotRow);

                Complex pivotVal = augment.Content[pivot * augment.Cols + pivot];

                augment.scaleRow(pivot, 1 / pivotVal);

                for (int r = 0; r < n; r++)
                {
                    if (r == pivot) continue;

                    Complex factor = augment.Content[r * augment.Cols + pivot];

                    if (factor != 0)
                    {
                        for (int c = 0; c < augment.Cols; c++)
                        {
                            augment.Content[r * augment.Cols + c] -=
                                factor * augment.Content[pivot * augment.Cols + c];
                        }
                    }
                }
            }

            Matrix inv = new Matrix(n, n);

            for (int r = 0; r < n; r++)
            {
                Array.Copy(
                    augment.Content,
                    r * augment.Cols + n,
                    inv.Content,
                    r * n,
                    n
                );
            }

            return inv;
        }
        
        
        
        public Matrix convolute(Matrix  m)
        {
            if (Cols != m.Cols || Cols != 1) throw new ArgumentException("cannot convolute non-vectors");
            Matrix output = new Matrix(1, Rows + m.Rows - 1);

            for (int i = 0; i < Rows; i++)
            {
                Complex a = Content[i];

                for (int j = 0; j < m.Rows; j++)
                {
                    output.Content[i + j] += a * m.Content[j];
                }
            }

            return output;
            
        }

        public static readonly Matrix kronecker = new([1]);

        
        public static Matrix operator *(Matrix  a, Matrix  b)
        {
            //diagonals
            if (a._isDiagonal)
            {
                if (b._isDiagonal) return a._diag * b._diag;
                return a._diag * b;
            }
            if (b._isDiagonal) return b._diag * a;
            
            //vectors
            if (a.Cols == b.Cols && a.Cols == 1 && a.Rows == b.Rows)
            {
                return a.Transpose() * b;
            }
            
            //matrices
            if (a.Cols != b.Rows) throw new ArithmeticException("Matrix dimensions invalid for multiplication");
            Matrix output = new Matrix(b.Cols, a.Rows);
            
            for (int row = 0; row < a.Rows; row++)
            {
                for (int col = 0; col < b.Cols; col++)
                {
                    Complex sum = 0;

                    for (int k = 0; k < a.Cols; k++)
                    {
                        sum += a.Content[row * a.Cols + k]
                               * b.Content[k * b.Cols + col];
                    }

                    output.Content[row * output.Cols + col] = sum;
                }
            }

            return output;
        }
        public static Matrix operator *(Matrix  a, Complex b)
        {
            Matrix output = new Matrix(a.Cols, a.Rows);
            for (var i = 0; i < a.Cols * a.Rows; i++)
            {
                output.Content[i] = a.Content[i] * b;
            }
            return output;
        }
        public static Matrix operator *(Complex  a, Matrix b)
        {
            Matrix output = new Matrix(b.Cols, b.Rows);
            for (var i = 0; i < b.Cols * b.Rows; i++)
            {
                output.Content[i] = b.Content[i] * a;
            }
            return output;
        }

        public static Matrix operator /(Matrix a, Matrix b)
        {
            Matrix result = a * b.inverse();
            result.OOMsanitise();
            return result;
        }
        public static Matrix operator /(Matrix a, Complex b)
        {
            return a * (1/b);
        }
        public static Matrix operator /(Complex a, Matrix b)
        {
            return a * b.inverse();
        }
        
        public Boolean isSquare()
        {
            return Cols == Rows;
        }
        
        public Complex Trace()
        {
            Complex result = new Complex();
            if(!isSquare()) throw new ArithmeticException("cannot calculate trace of nonsquare matrix");


            for (int i = 0; i < Rows; i++) result += Content[i * (Rows + 1)];
            
            
            return result;
        }
        
        public static implicit operator Matrix(Complex z)
        {
            return new Matrix(z);
        }
        public static implicit operator Matrix(double z)
        {
            return new Matrix(z);
        }

        public Polynomial CharacteristicPolynomial()
        {
            if (!isSquare()) throw new ArithmeticException("cannot calculate characteristic of nonsquare matrix");

            int n = Rows;

            Matrix b = 1;
            Complex[] coeff = new Complex[n + 1];
            coeff[n] = 1;

            for (int k = 1; k <= n; k++)
            {
                b = this * b;
                Complex ck = -b.Trace() / k;
                coeff[n - k] = ck;
                b += ck;
            }
            return new Polynomial { Coefficients = coeff };
        }

        public Complex[] Eigenvalues()
        {
            return CharacteristicPolynomial().Roots;
        }
        public Complex Determinant()
        {
            return CharacteristicPolynomial().Coefficients[0];
        }

        public void OOMsanitise()
        {
            int[] oom = new int[Cols*Rows];
            for (int i = 0; i < Cols * Rows; i++)
            {
                if (Content[i].SquareMagnitude() == 0)
                {
                    oom[i] = -99;
                    continue;
                }
                oom[i] = (int)(Math.Log10(Content[i].SquareMagnitude())/2);

            }
               
            int[] oomDiff = new int[Cols * Rows];
            Array.Copy(oom, oomDiff, oomDiff.Length);
            Array.Sort(oomDiff);
            int maxOOM = oomDiff[Cols * Rows - 1];
            int diff = maxOOM-oomDiff[0];
            if (diff < 12) return;
            for (int i = 0; i < Cols*Rows; i++)
            {
                if (oom[i] + 9 >= maxOOM) continue;
                Content[i] = 0;
                    
            }
            
        }

        private static Matrix Identity(int n)
        {
            Matrix output = new Matrix(n, n);

            for (int i = 0; i < n; i++)
            {
                output.Content[i + i * n] = 1;
            }

            return output;
        }
        public Matrix concatColumns(params Matrix[] matrices)
        {
            for (var i = 0; i < matrices.Length; i++)
            {
                if (matrices[i]._isDiagonal) matrices[i] = Identity(Rows) * matrices[i]._diag;
            }
            int totalCols = Cols;
            for (int i = 0; i < matrices.Length; i++)
            {
                if (matrices[i].Rows != Rows)
                    throw new ArgumentException("matrix #" + (i + 1) + " has incorrect amount of rows");
                totalCols += matrices[i].Cols;
            }
            Matrix output = new Matrix(totalCols, Rows);
            for (int row = 0; row < Rows; row++)
                for (int col = 0; col < Cols; col++)
                    output.Content[col + row * totalCols] = Content[col + row * Cols];
            int colOffset = Cols;

            for (int m = 0; m < matrices.Length; m++)
            {
                Matrix mat = matrices[m];

                for (int row = 0; row < Rows; row++)
                {
                    for (int col = 0; col < mat.Cols; col++)
                    {
                        output.Content[(col + colOffset) + row * totalCols] =
                            mat.Content[col + row * mat.Cols];
                    }
                }
                colOffset += mat.Cols;
            }

            return output;
        }
        public Matrix concatRows(params Matrix[] matrices)
        {
            int totalRows = Rows;

            for (int i = 0; i < matrices.Length; i++)
            {
                if (matrices[i].Cols != Cols)
                    throw new ArgumentException("matrix #" + (i + 1) + " has incorrect amount of columns");

                totalRows += matrices[i].Rows;
            }

            Matrix output = new Matrix(Cols, totalRows);

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    output.Content[col + row * Cols] =
                        Content[col + row * Cols];
                }
            }

            int rowOffset = Rows;

            for (int m = 0; m < matrices.Length; m++)
            {
                Matrix mat = matrices[m];

                for (int row = 0; row < mat.Rows; row++)
                {
                    for (int col = 0; col < Cols; col++)
                    {
                        output.Content[col + (row + rowOffset) * Cols] =
                            mat.Content[col + row * Cols];
                    }
                }

                rowOffset += mat.Rows;
            }

            return output;
        }

        public override string ToString()
        {
            if (_isDiagonal)
            {
                return _diag+"I";
            }
            
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            for (int row = 0; row < Rows; row++)
            {
                sb.Append("[ ");

                for (int col = 0; col < Cols; col++)
                {
                    sb.Append(Content[col + row * Cols]);

                    if (col < Cols - 1)
                        sb.Append(", ");
                }

                sb.Append(" ]");

                if (row < Rows - 1)
                    sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
