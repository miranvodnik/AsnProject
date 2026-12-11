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
	// class associated with syntax rule conditional-or-expression
	//

	[DataContract]
	public class	conditional_or_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule conditional-or-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule conditional-or-expression
		{
			g_conditional_or_expression_1 = 1,	// relational-expression

			g_conditional_or_expression_2 = 2,	// conditional-or-expression '==' conditional-or-expression Left

			g_conditional_or_expression_3 = 3,	// conditional-or-expression '!=' conditional-or-expression Left

			g_conditional_or_expression_4 = 4,	// conditional-or-expression '&' conditional-or-expression 1 Left

			g_conditional_or_expression_5 = 5,	// conditional-or-expression '^' conditional-or-expression 2 Left

			g_conditional_or_expression_6 = 6,	// conditional-or-expression '|' conditional-or-expression 3 Left

			g_conditional_or_expression_7 = 7,	// conditional-or-expression '&&' conditional-or-expression 4 Left

			g_conditional_or_expression_8 = 8,	// conditional-or-expression '||' conditional-or-expression 5 Left

		};
		#endregion
		#region production markers associated with the syntax rule conditional-or-expression

		// markers associated with production: conditional-or-expression -> relational-expression

		public enum production_marker_1 : ushort
		{
			m_relational_expression,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '==' conditional-or-expression Left

		public enum production_marker_2 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '!=' conditional-or-expression Left

		public enum production_marker_3 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '&' conditional-or-expression 1 Left

		public enum production_marker_4 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '^' conditional-or-expression 2 Left

		public enum production_marker_5 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '|' conditional-or-expression 3 Left

		public enum production_marker_6 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '&&' conditional-or-expression 4 Left

		public enum production_marker_7 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};

		// markers associated with production: conditional-or-expression -> conditional-or-expression '||' conditional-or-expression 5 Left

		public enum production_marker_8 : ushort
		{
			m_conditional_or_expression,
			m_conditional_or_expression_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule conditional-or-expression

		// Constructor declaration(s) associated with production(s) of syntax rule conditional-or-expression

		//
		// Constructor associated with the following production(s)
		// conditional-or-expression -> relational-expression

		//

		public conditional_or_expression (relational_expression p_relational_expression) : base ((uint) ProductionID._conditional_or_expression_ID, (uint) production_kind.g_conditional_or_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_relational_expression = p_relational_expression;
		}

		//
		// Constructor associated with the following production(s)
		// conditional-or-expression -> conditional-or-expression '==' conditional-or-expression Left

		// conditional-or-expression -> conditional-or-expression '!=' conditional-or-expression Left

		// conditional-or-expression -> conditional-or-expression '&' conditional-or-expression 1 Left

		// conditional-or-expression -> conditional-or-expression '^' conditional-or-expression 2 Left

		// conditional-or-expression -> conditional-or-expression '|' conditional-or-expression 3 Left

		// conditional-or-expression -> conditional-or-expression '&&' conditional-or-expression 4 Left

		// conditional-or-expression -> conditional-or-expression '||' conditional-or-expression 5 Left

		//

		public conditional_or_expression (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1, int kind) : base ((uint) ProductionID._conditional_or_expression_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_conditional_or_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_eq_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_neq_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_and_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_xor_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_or_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_land_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_conditional_or_expression = p_conditional_or_expression;
				children[1] = m_lor_op = p_token;
				children[2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			default:
				{
					string[] args = new string[] { "conditional_or_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public conditional_or_expression () { }

		// Copy constructor

		public conditional_or_expression (conditional_or_expression p_conditional_or_expression) : base (p_conditional_or_expression.id, p_conditional_or_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_conditional_or_expression.appInfo;
			switch ((production_kind) p_conditional_or_expression.kind)
			{
				case production_kind.g_conditional_or_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_relational_expression = (p_conditional_or_expression.m_relational_expression != null) ? new relational_expression (p_conditional_or_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					break;
				case production_kind.g_conditional_or_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_eq_op = (p_conditional_or_expression.m_eq_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_eq_op) : null) != null) m_eq_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_neq_op = (p_conditional_or_expression.m_neq_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_neq_op) : null) != null) m_neq_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_and_op = (p_conditional_or_expression.m_and_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_and_op) : null) != null) m_and_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_xor_op = (p_conditional_or_expression.m_xor_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_xor_op) : null) != null) m_xor_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_or_op = (p_conditional_or_expression.m_or_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_or_op) : null) != null) m_or_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_land_op = (p_conditional_or_expression.m_land_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_land_op) : null) != null) m_land_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				case production_kind.g_conditional_or_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_conditional_or_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_lor_op = (p_conditional_or_expression.m_lor_op != null) ? new SyntaxTreeToken (p_conditional_or_expression.m_lor_op) : null) != null) m_lor_op.parent = this;
					if ((children [2] = m_conditional_or_expression_1 = (p_conditional_or_expression.m_conditional_or_expression_1 != null) ? new conditional_or_expression (p_conditional_or_expression.m_conditional_or_expression_1) : null) != null) m_conditional_or_expression_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "conditional_or_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new conditional_or_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_relational_expression?.Dispose ();
			m_conditional_or_expression?.Dispose ();
			m_conditional_or_expression_1?.Dispose ();
			m_eq_op?.Dispose ();
			m_neq_op?.Dispose ();
			m_and_op?.Dispose ();
			m_xor_op?.Dispose ();
			m_or_op?.Dispose ();
			m_land_op?.Dispose ();
			m_lor_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule conditional-or-expression

		// Content changing function(s) associated with production(s) of syntax rule conditional-or-expression

		//
		// Content changing function associated with following production(s)
		// conditional-or-expression -> relational-expression

		//

		public void change(relational_expression p_relational_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_conditional_or_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_relational_expression = p_relational_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// conditional-or-expression -> conditional-or-expression '==' conditional-or-expression Left

		// conditional-or-expression -> conditional-or-expression '!=' conditional-or-expression Left

		// conditional-or-expression -> conditional-or-expression '&' conditional-or-expression 1 Left

		// conditional-or-expression -> conditional-or-expression '^' conditional-or-expression 2 Left

		// conditional-or-expression -> conditional-or-expression '|' conditional-or-expression 3 Left

		// conditional-or-expression -> conditional-or-expression '&&' conditional-or-expression 4 Left

		// conditional-or-expression -> conditional-or-expression '||' conditional-or-expression 5 Left

		//

		public void change(conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_conditional_or_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_eq_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_neq_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_and_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_xor_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_or_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_land_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			case production_kind.g_conditional_or_expression_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_conditional_or_expression = p_conditional_or_expression;
				children [1] = m_lor_op = p_token;
				children [2] = m_conditional_or_expression_1 = p_conditional_or_expression_1;
				break;
			default:
				{
					string[] args = new string[] { "conditional_or_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule conditional-or-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_relational_expression != null) && m_relational_expression.checkInclusion (element) ||
				(m_conditional_or_expression != null) && m_conditional_or_expression.checkInclusion (element) ||
				(m_conditional_or_expression_1 != null) && m_conditional_or_expression_1.checkInclusion (element) ||
				(m_eq_op != null) && m_eq_op.checkInclusion (element) ||
				(m_neq_op != null) && m_neq_op.checkInclusion (element) ||
				(m_and_op != null) && m_and_op.checkInclusion (element) ||
				(m_xor_op != null) && m_xor_op.checkInclusion (element) ||
				(m_or_op != null) && m_or_op.checkInclusion (element) ||
				(m_land_op != null) && m_land_op.checkInclusion (element) ||
				(m_lor_op != null) && m_lor_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule conditional-or-expression

		//
		// emit production tree node associated with any production of syntax rule conditional-or-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_conditional_or_expression_1:
					// emit syntax tree node associated with production
					// conditional-or-expression: relational-expression

					s += m_relational_expression.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_2:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_eq_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_3:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_neq_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_4:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_and_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_5:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_xor_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_6:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_or_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_7:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_land_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_8:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_lor_op.Emit (depth - 1);
					s += " ";
					s += m_conditional_or_expression_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule conditional-or-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "conditional_or_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_conditional_or_expression_1:
					// emit syntax tree node associated with production
					// conditional-or-expression: relational-expression

					s += m_relational_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_2:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "eq_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_3:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "neq_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_4:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "and_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_5:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "xor_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_6:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "or_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_7:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "land_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_or_expression_8:
					// emit syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lor_op";
					s += ' ';
					s += m_conditional_or_expression_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule conditional-or-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule conditional-or-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			conditional_or_expression.production_kind kind = (conditional_or_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case conditional_or_expression.production_kind.g_conditional_or_expression_1:
					// traverse syntax tree node associated with production
					// conditional-or-expression: relational-expression

						m_relational_expression.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_2:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_eq_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_3:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_neq_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_4:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_and_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_5:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_xor_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_6:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_or_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_7:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_land_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_8:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

						m_conditional_or_expression.Visit (visitor, appData);
						m_lor_op.Visit (visitor, appData);
						m_conditional_or_expression_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_relational_expression?.reparent (this);
			m_conditional_or_expression?.reparent (this);
			m_conditional_or_expression_1?.reparent (this);

			m_eq_op?.reparent (this);
			m_neq_op?.reparent (this);
			m_and_op?.reparent (this);
			m_xor_op?.reparent (this);
			m_or_op?.reparent (this);
			m_land_op?.reparent (this);
			m_lor_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule conditional-or-expression
		//

		public void _init ()
		{
			m_relational_expression = null;
			m_conditional_or_expression = null;
			m_conditional_or_expression_1 = null;
			m_eq_op = null;
			m_neq_op = null;
			m_and_op = null;
			m_xor_op = null;
			m_or_op = null;
			m_land_op = null;
			m_lor_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule conditional-or-expression

		// counter of all nodes associated with syntax rule conditional-or-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule conditional-or-expression
		[DataMember (Name = "m_relational_expression")] public relational_expression m_relational_expression { get; private set; }
		[DataMember (Name = "m_conditional_or_expression")] public conditional_or_expression m_conditional_or_expression { get; private set; }
		[DataMember (Name = "m_conditional_or_expression_1")] public conditional_or_expression m_conditional_or_expression_1 { get; private set; }
		[DataMember (Name = "m_eq_op")] public SyntaxTreeToken m_eq_op { get; private set; }
		[DataMember (Name = "m_neq_op")] public SyntaxTreeToken m_neq_op { get; private set; }
		[DataMember (Name = "m_and_op")] public SyntaxTreeToken m_and_op { get; private set; }
		[DataMember (Name = "m_xor_op")] public SyntaxTreeToken m_xor_op { get; private set; }
		[DataMember (Name = "m_or_op")] public SyntaxTreeToken m_or_op { get; private set; }
		[DataMember (Name = "m_land_op")] public SyntaxTreeToken m_land_op { get; private set; }
		[DataMember (Name = "m_lor_op")] public SyntaxTreeToken m_lor_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule conditional-or-expression

		// delegate function (callback) prototype associated with syntax rule conditional-or-expression
		public delegate bool conditional_or_expression_Callback (SyntaxTreeCallbackReason reason, conditional_or_expression.production_kind kind, conditional_or_expression p_conditional_or_expression);

		// event associated with syntax rule conditional-or-expression
		public event conditional_or_expression_Callback conditional_or_expression_Event;

		// event trigger associated with syntax rule conditional-or-expression
		public bool Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason reason, conditional_or_expression.production_kind kind, conditional_or_expression p_conditional_or_expression)
		{
			bool? status = conditional_or_expression_Event?.Invoke (reason, kind, p_conditional_or_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule conditional-or-expression
		//
		// traverse syntax tree node associated with any production of syntax rule conditional-or-expression
		//

		public void Traverse (conditional_or_expression p_conditional_or_expression)
		{
			if (p_conditional_or_expression.isLocked())
				return;
			p_conditional_or_expression.dolock();
			conditional_or_expression.production_kind kind = (conditional_or_expression.production_kind) p_conditional_or_expression.kind;
			p_conditional_or_expression.turn_reset ();
			if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_conditional_or_expression))
			switch (kind)
			{
				case conditional_or_expression.production_kind.g_conditional_or_expression_1:
					// traverse syntax tree node associated with production
					// conditional-or-expression: relational-expression

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_relational_expression);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_2:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_3:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_4:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_5:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_6:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_7:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_8:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression);
					p_conditional_or_expression.turn_inc ();
					if (Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression))
						Traverse (p_conditional_or_expression.m_conditional_or_expression_1);
					p_conditional_or_expression.turn_inc ();
					Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_or_expression);
				break;
			}
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_conditional_or_expression);
			p_conditional_or_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule conditional-or-expression
		//

		public void TraverseCommon (conditional_or_expression p_conditional_or_expression)
		{
			conditional_or_expression.production_kind kind = (conditional_or_expression.production_kind) p_conditional_or_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_conditional_or_expression))
			switch (kind)
			{
				case conditional_or_expression.production_kind.g_conditional_or_expression_1:
					// traverse syntax tree node associated with production
					// conditional-or-expression: relational-expression

						TraverseCommon (p_conditional_or_expression.m_relational_expression);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_2:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_eq_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_3:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_neq_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_4:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_and_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_5:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_xor_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_6:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_or_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_7:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_land_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
				case conditional_or_expression.production_kind.g_conditional_or_expression_8:
					// traverse syntax tree node associated with production
					// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression);
						TraverseCommon (p_conditional_or_expression.m_lor_op);
						TraverseCommon (p_conditional_or_expression.m_conditional_or_expression_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_conditional_or_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule conditional-or-expression

		//
		// create syntax tree node associated with production
		// conditional-or-expression: relational-expression

		//

		public conditional_or_expression conditional_or_expression_1 (relational_expression p_relational_expression)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_relational_expression);
			p_relational_expression.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_1, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '==' conditional-or-expression Left

		//

		public conditional_or_expression conditional_or_expression_2 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 2);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_2, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '!=' conditional-or-expression Left

		//

		public conditional_or_expression conditional_or_expression_3 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 3);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_3, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '&' conditional-or-expression 1 Left

		//

		public conditional_or_expression conditional_or_expression_4 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 4);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_4, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '^' conditional-or-expression 2 Left

		//

		public conditional_or_expression conditional_or_expression_5 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 5);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_5, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '|' conditional-or-expression 3 Left

		//

		public conditional_or_expression conditional_or_expression_6 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 6);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_6, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '&&' conditional-or-expression 4 Left

		//

		public conditional_or_expression conditional_or_expression_7 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 7);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_7, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-or-expression: conditional-or-expression '||' conditional-or-expression 5 Left

		//

		public conditional_or_expression conditional_or_expression_8 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, conditional_or_expression p_conditional_or_expression_1)
		{
			conditional_or_expression p_conditional_or_expression_ref = new conditional_or_expression(p_conditional_or_expression, p_token, p_conditional_or_expression_1, 8);
			p_conditional_or_expression.parent = p_conditional_or_expression_ref;
			p_token.parent = p_conditional_or_expression_ref;
			p_conditional_or_expression_1.parent = p_conditional_or_expression_ref;
			Raise_conditional_or_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_or_expression.production_kind.g_conditional_or_expression_8, p_conditional_or_expression_ref);
			return p_conditional_or_expression_ref;
		}
		#endregion
	};
}
