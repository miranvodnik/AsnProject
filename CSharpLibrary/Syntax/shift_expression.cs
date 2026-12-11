//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule shift-expression
	//

	[DataContract]
	public class	shift_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule shift-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule shift-expression
		{
			g_shift_expression_1 = 1,	// unary-expression

			g_shift_expression_2 = 2,	// shift-expression '*' shift-expression Left

			g_shift_expression_3 = 3,	// shift-expression '/' shift-expression Left

			g_shift_expression_4 = 4,	// shift-expression '%' shift-expression Left

			g_shift_expression_5 = 5,	// shift-expression '+' shift-expression 1 Left

			g_shift_expression_6 = 6,	// shift-expression '-' shift-expression 1 Left

			g_shift_expression_7 = 7,	// shift-expression '<<' shift-expression 2 Left

			g_shift_expression_8 = 8,	// shift-expression right-shift shift-expression 2 Left

		};
		#endregion
		#region production markers associated with the syntax rule shift-expression

		// markers associated with production: shift-expression -> unary-expression

		public enum production_marker_1 : ushort
		{
			m_unary_expression,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '*' shift-expression Left

		public enum production_marker_2 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '/' shift-expression Left

		public enum production_marker_3 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '%' shift-expression Left

		public enum production_marker_4 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '+' shift-expression 1 Left

		public enum production_marker_5 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '-' shift-expression 1 Left

		public enum production_marker_6 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression '<<' shift-expression 2 Left

		public enum production_marker_7 : ushort
		{
			m_shift_expression,
			m_shift_expression_1,
			final
		};

		// markers associated with production: shift-expression -> shift-expression right-shift shift-expression 2 Left

		public enum production_marker_8 : ushort
		{
			m_shift_expression,
			m_right_shift,
			m_shift_expression_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule shift-expression

		// Constructor declaration(s) associated with production(s) of syntax rule shift-expression

		//
		// Constructor associated with the following production(s)
		// shift-expression -> unary-expression

		//

		public shift_expression (unary_expression p_unary_expression) : base ((uint) ProductionID._shift_expression_ID, (uint) production_kind.g_shift_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unary_expression = p_unary_expression;
		}

		//
		// Constructor associated with the following production(s)
		// shift-expression -> shift-expression '*' shift-expression Left

		// shift-expression -> shift-expression '/' shift-expression Left

		// shift-expression -> shift-expression '%' shift-expression Left

		// shift-expression -> shift-expression '+' shift-expression 1 Left

		// shift-expression -> shift-expression '-' shift-expression 1 Left

		// shift-expression -> shift-expression '<<' shift-expression 2 Left

		//

		public shift_expression (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1, int kind) : base ((uint) ProductionID._shift_expression_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_shift_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_mul_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_div_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_mod_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_add_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_sub_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_shift_expression = p_shift_expression;
				children[1] = m_lsh_op = p_token;
				children[2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			default:
				{
					string[] args = new string[] { "shift_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// shift-expression -> shift-expression right-shift shift-expression 2 Left

		//

		public shift_expression (shift_expression p_shift_expression, right_shift p_right_shift, shift_expression p_shift_expression_1) : base ((uint) ProductionID._shift_expression_ID, (uint) production_kind.g_shift_expression_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_shift_expression = p_shift_expression;
			children[1] = m_right_shift = p_right_shift;
			children[2] = m_shift_expression_1 = p_shift_expression_1;
		}

		public shift_expression () { }

		// Copy constructor

		public shift_expression (shift_expression p_shift_expression) : base (p_shift_expression.id, p_shift_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_shift_expression.appInfo;
			switch ((production_kind) p_shift_expression.kind)
			{
				case production_kind.g_shift_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unary_expression = (p_shift_expression.m_unary_expression != null) ? new unary_expression (p_shift_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				case production_kind.g_shift_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_mul_op = (p_shift_expression.m_mul_op != null) ? new SyntaxTreeToken (p_shift_expression.m_mul_op) : null) != null) m_mul_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_div_op = (p_shift_expression.m_div_op != null) ? new SyntaxTreeToken (p_shift_expression.m_div_op) : null) != null) m_div_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_mod_op = (p_shift_expression.m_mod_op != null) ? new SyntaxTreeToken (p_shift_expression.m_mod_op) : null) != null) m_mod_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_add_op = (p_shift_expression.m_add_op != null) ? new SyntaxTreeToken (p_shift_expression.m_add_op) : null) != null) m_add_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_sub_op = (p_shift_expression.m_sub_op != null) ? new SyntaxTreeToken (p_shift_expression.m_sub_op) : null) != null) m_sub_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_lsh_op = (p_shift_expression.m_lsh_op != null) ? new SyntaxTreeToken (p_shift_expression.m_lsh_op) : null) != null) m_lsh_op.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				case production_kind.g_shift_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_shift_expression = (p_shift_expression.m_shift_expression != null) ? new shift_expression (p_shift_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					if ((children [1] = m_right_shift = (p_shift_expression.m_right_shift != null) ? new right_shift (p_shift_expression.m_right_shift) : null) != null) m_right_shift.parent = this;
					if ((children [2] = m_shift_expression_1 = (p_shift_expression.m_shift_expression_1 != null) ? new shift_expression (p_shift_expression.m_shift_expression_1) : null) != null) m_shift_expression_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "shift_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new shift_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unary_expression?.Dispose ();
			m_shift_expression?.Dispose ();
			m_shift_expression_1?.Dispose ();
			m_mul_op?.Dispose ();
			m_div_op?.Dispose ();
			m_mod_op?.Dispose ();
			m_add_op?.Dispose ();
			m_sub_op?.Dispose ();
			m_lsh_op?.Dispose ();
			m_right_shift?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule shift-expression

		// Content changing function(s) associated with production(s) of syntax rule shift-expression

		//
		// Content changing function associated with following production(s)
		// shift-expression -> unary-expression

		//

		public void change(unary_expression p_unary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_shift_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unary_expression = p_unary_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// shift-expression -> shift-expression '*' shift-expression Left

		// shift-expression -> shift-expression '/' shift-expression Left

		// shift-expression -> shift-expression '%' shift-expression Left

		// shift-expression -> shift-expression '+' shift-expression 1 Left

		// shift-expression -> shift-expression '-' shift-expression 1 Left

		// shift-expression -> shift-expression '<<' shift-expression 2 Left

		//

		public void change(shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_shift_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_mul_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_div_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_mod_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_add_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_sub_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			case production_kind.g_shift_expression_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_shift_expression = p_shift_expression;
				children [1] = m_lsh_op = p_token;
				children [2] = m_shift_expression_1 = p_shift_expression_1;
				break;
			default:
				{
					string[] args = new string[] { "shift_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// shift-expression -> shift-expression right-shift shift-expression 2 Left

		//

		public void change(shift_expression p_shift_expression, right_shift p_right_shift, shift_expression p_shift_expression_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_shift_expression_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_shift_expression = p_shift_expression;
			children [1] = m_right_shift = p_right_shift;
			children [2] = m_shift_expression_1 = p_shift_expression_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule shift-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				(m_shift_expression != null) && m_shift_expression.checkInclusion (element) ||
				(m_shift_expression_1 != null) && m_shift_expression_1.checkInclusion (element) ||
				(m_mul_op != null) && m_mul_op.checkInclusion (element) ||
				(m_div_op != null) && m_div_op.checkInclusion (element) ||
				(m_mod_op != null) && m_mod_op.checkInclusion (element) ||
				(m_add_op != null) && m_add_op.checkInclusion (element) ||
				(m_sub_op != null) && m_sub_op.checkInclusion (element) ||
				(m_lsh_op != null) && m_lsh_op.checkInclusion (element) ||
				(m_right_shift != null) && m_right_shift.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule shift-expression

		//
		// emit production tree node associated with any production of syntax rule shift-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_shift_expression_1:
					// emit syntax tree node associated with production
					// shift-expression: unary-expression

					s += m_unary_expression.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_2:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '*' shift-expression Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_mul_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_3:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '/' shift-expression Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_div_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_4:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '%' shift-expression Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_mod_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_5:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '+' shift-expression 1 Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_add_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_6:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '-' shift-expression 1 Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_sub_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_7:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '<<' shift-expression 2 Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_lsh_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_shift_expression_8:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression right-shift shift-expression 2 Left

					s += m_shift_expression.Emit (depth - 1);
					s += " ";
					s += m_right_shift.Emit (depth - 1);
					s += " ";
					s += m_shift_expression_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule shift-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "shift_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_shift_expression_1:
					// emit syntax tree node associated with production
					// shift-expression: unary-expression

					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_2:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '*' shift-expression Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "mul_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_3:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '/' shift-expression Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "div_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_4:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '%' shift-expression Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "mod_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_5:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '+' shift-expression 1 Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "add_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_6:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '-' shift-expression 1 Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "sub_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_7:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression '<<' shift-expression 2 Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lsh_op";
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_shift_expression_8:
					// emit syntax tree node associated with production
					// shift-expression: shift-expression right-shift shift-expression 2 Left

					s += m_shift_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_right_shift.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_shift_expression_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule shift-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule shift-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			shift_expression.production_kind kind = (shift_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case shift_expression.production_kind.g_shift_expression_1:
					// traverse syntax tree node associated with production
					// shift-expression: unary-expression

						m_unary_expression.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_2:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '*' shift-expression Left

						m_shift_expression.Visit (visitor, appData);
						m_mul_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_3:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '/' shift-expression Left

						m_shift_expression.Visit (visitor, appData);
						m_div_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_4:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '%' shift-expression Left

						m_shift_expression.Visit (visitor, appData);
						m_mod_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_5:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '+' shift-expression 1 Left

						m_shift_expression.Visit (visitor, appData);
						m_add_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_6:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '-' shift-expression 1 Left

						m_shift_expression.Visit (visitor, appData);
						m_sub_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_7:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '<<' shift-expression 2 Left

						m_shift_expression.Visit (visitor, appData);
						m_lsh_op.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
				case shift_expression.production_kind.g_shift_expression_8:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression right-shift shift-expression 2 Left

						m_shift_expression.Visit (visitor, appData);
						m_right_shift.Visit (visitor, appData);
						m_shift_expression_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unary_expression?.reparent (this);
			m_shift_expression?.reparent (this);
			m_shift_expression_1?.reparent (this);

			m_mul_op?.reparent (this);
			m_div_op?.reparent (this);
			m_mod_op?.reparent (this);
			m_add_op?.reparent (this);
			m_sub_op?.reparent (this);
			m_lsh_op?.reparent (this);
			m_right_shift?.reparent (this);
		}

		//
		// initialize object associated with syntax rule shift-expression
		//

		public void _init ()
		{
			m_unary_expression = null;
			m_shift_expression = null;
			m_shift_expression_1 = null;
			m_mul_op = null;
			m_div_op = null;
			m_mod_op = null;
			m_add_op = null;
			m_sub_op = null;
			m_lsh_op = null;
			m_right_shift = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule shift-expression

		// counter of all nodes associated with syntax rule shift-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule shift-expression
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		[DataMember (Name = "m_shift_expression")] public shift_expression m_shift_expression { get; private set; }
		[DataMember (Name = "m_shift_expression_1")] public shift_expression m_shift_expression_1 { get; private set; }
		[DataMember (Name = "m_mul_op")] public SyntaxTreeToken m_mul_op { get; private set; }
		[DataMember (Name = "m_div_op")] public SyntaxTreeToken m_div_op { get; private set; }
		[DataMember (Name = "m_mod_op")] public SyntaxTreeToken m_mod_op { get; private set; }
		[DataMember (Name = "m_add_op")] public SyntaxTreeToken m_add_op { get; private set; }
		[DataMember (Name = "m_sub_op")] public SyntaxTreeToken m_sub_op { get; private set; }
		[DataMember (Name = "m_lsh_op")] public SyntaxTreeToken m_lsh_op { get; private set; }
		[DataMember (Name = "m_right_shift")] public right_shift m_right_shift { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule shift-expression

		// delegate function (callback) prototype associated with syntax rule shift-expression
		public delegate bool shift_expression_Callback (SyntaxTreeCallbackReason reason, shift_expression.production_kind kind, shift_expression p_shift_expression);

		// event associated with syntax rule shift-expression
		public event shift_expression_Callback shift_expression_Event;

		// event trigger associated with syntax rule shift-expression
		public bool Raise_shift_expression_Event (SyntaxTreeCallbackReason reason, shift_expression.production_kind kind, shift_expression p_shift_expression)
		{
			bool? status = shift_expression_Event?.Invoke (reason, kind, p_shift_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule shift-expression
		//
		// traverse syntax tree node associated with any production of syntax rule shift-expression
		//

		public void Traverse (shift_expression p_shift_expression)
		{
			if (p_shift_expression.isLocked())
				return;
			p_shift_expression.dolock();
			shift_expression.production_kind kind = (shift_expression.production_kind) p_shift_expression.kind;
			p_shift_expression.turn_reset ();
			if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_shift_expression))
			switch (kind)
			{
				case shift_expression.production_kind.g_shift_expression_1:
					// traverse syntax tree node associated with production
					// shift-expression: unary-expression

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_unary_expression);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_2:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '*' shift-expression Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_3:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '/' shift-expression Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_4:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '%' shift-expression Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_5:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '+' shift-expression 1 Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_6:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '-' shift-expression 1 Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_7:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '<<' shift-expression 2 Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_8:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression right-shift shift-expression 2 Left

					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_right_shift);
					p_shift_expression.turn_inc ();
					if (Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression))
						Traverse (p_shift_expression.m_shift_expression_1);
					p_shift_expression.turn_inc ();
					Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_shift_expression);
				break;
			}
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_shift_expression);
			p_shift_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule shift-expression
		//

		public void TraverseCommon (shift_expression p_shift_expression)
		{
			shift_expression.production_kind kind = (shift_expression.production_kind) p_shift_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_shift_expression))
			switch (kind)
			{
				case shift_expression.production_kind.g_shift_expression_1:
					// traverse syntax tree node associated with production
					// shift-expression: unary-expression

						TraverseCommon (p_shift_expression.m_unary_expression);
				break;
				case shift_expression.production_kind.g_shift_expression_2:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '*' shift-expression Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_mul_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_3:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '/' shift-expression Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_div_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_4:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '%' shift-expression Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_mod_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_5:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '+' shift-expression 1 Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_add_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_6:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '-' shift-expression 1 Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_sub_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_7:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression '<<' shift-expression 2 Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_lsh_op);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
				case shift_expression.production_kind.g_shift_expression_8:
					// traverse syntax tree node associated with production
					// shift-expression: shift-expression right-shift shift-expression 2 Left

						TraverseCommon (p_shift_expression.m_shift_expression);
						TraverseCommon (p_shift_expression.m_right_shift);
						TraverseCommon (p_shift_expression.m_shift_expression_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_shift_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule shift-expression

		//
		// create syntax tree node associated with production
		// shift-expression: unary-expression

		//

		public shift_expression shift_expression_1 (unary_expression p_unary_expression)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_unary_expression);
			p_unary_expression.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_1, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '*' shift-expression Left

		//

		public shift_expression shift_expression_2 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 2);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_2, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '/' shift-expression Left

		//

		public shift_expression shift_expression_3 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 3);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_3, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '%' shift-expression Left

		//

		public shift_expression shift_expression_4 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 4);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_4, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '+' shift-expression 1 Left

		//

		public shift_expression shift_expression_5 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 5);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_5, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '-' shift-expression 1 Left

		//

		public shift_expression shift_expression_6 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 6);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_6, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression '<<' shift-expression 2 Left

		//

		public shift_expression shift_expression_7 (shift_expression p_shift_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_token, p_shift_expression_1, 7);
			p_shift_expression.parent = p_shift_expression_ref;
			p_token.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_7, p_shift_expression_ref);
			return p_shift_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// shift-expression: shift-expression right-shift shift-expression 2 Left

		//

		public shift_expression shift_expression_8 (shift_expression p_shift_expression, right_shift p_right_shift, shift_expression p_shift_expression_1)
		{
			shift_expression p_shift_expression_ref = new shift_expression(p_shift_expression, p_right_shift, p_shift_expression_1);
			p_shift_expression.parent = p_shift_expression_ref;
			p_right_shift.parent = p_shift_expression_ref;
			p_shift_expression_1.parent = p_shift_expression_ref;
			Raise_shift_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, shift_expression.production_kind.g_shift_expression_8, p_shift_expression_ref);
			return p_shift_expression_ref;
		}
		#endregion
	};
}
