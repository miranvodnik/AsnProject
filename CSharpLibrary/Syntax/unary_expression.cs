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
	// class associated with syntax rule unary-expression
	//

	[DataContract]
	public class	unary_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unary-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unary-expression
		{
			g_unary_expression_1 = 1,	// primary-expression

			g_unary_expression_2 = 2,	// '+' unary-expression

			g_unary_expression_3 = 3,	// '-' unary-expression

			g_unary_expression_4 = 4,	// '!' unary-expression

			g_unary_expression_5 = 5,	// '~' unary-expression

			g_unary_expression_6 = 6,	// pre-increment-expression

			g_unary_expression_7 = 7,	// pre-decrement-expression

			g_unary_expression_8 = 8,	// cast-expression

			g_unary_expression_9 = 9,	// await-expression

			g_unary_expression_10 = 10,	// pointer-indirection-expression

			g_unary_expression_11 = 11,	// addressof-expression

		};
		#endregion
		#region production markers associated with the syntax rule unary-expression

		// markers associated with production: unary-expression -> primary-expression

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			final
		};

		// markers associated with production: unary-expression -> '+' unary-expression

		public enum production_marker_2 : ushort
		{
			m_unary_expression,
			final
		};

		// markers associated with production: unary-expression -> '-' unary-expression

		public enum production_marker_3 : ushort
		{
			m_unary_expression,
			final
		};

		// markers associated with production: unary-expression -> '!' unary-expression

		public enum production_marker_4 : ushort
		{
			m_unary_expression,
			final
		};

		// markers associated with production: unary-expression -> '~' unary-expression

		public enum production_marker_5 : ushort
		{
			m_unary_expression,
			final
		};

		// markers associated with production: unary-expression -> pre-increment-expression

		public enum production_marker_6 : ushort
		{
			m_pre_increment_expression,
			final
		};

		// markers associated with production: unary-expression -> pre-decrement-expression

		public enum production_marker_7 : ushort
		{
			m_pre_decrement_expression,
			final
		};

		// markers associated with production: unary-expression -> cast-expression

		public enum production_marker_8 : ushort
		{
			m_cast_expression,
			final
		};

		// markers associated with production: unary-expression -> await-expression

		public enum production_marker_9 : ushort
		{
			m_await_expression,
			final
		};

		// markers associated with production: unary-expression -> pointer-indirection-expression

		public enum production_marker_10 : ushort
		{
			m_pointer_indirection_expression,
			final
		};

		// markers associated with production: unary-expression -> addressof-expression

		public enum production_marker_11 : ushort
		{
			m_addressof_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unary-expression

		// Constructor declaration(s) associated with production(s) of syntax rule unary-expression

		//
		// Constructor associated with the following production(s)
		// unary-expression -> primary-expression

		//

		public unary_expression (primary_expression p_primary_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_primary_expression = p_primary_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> '+' unary-expression

		// unary-expression -> '-' unary-expression

		// unary-expression -> '!' unary-expression

		// unary-expression -> '~' unary-expression

		//

		public unary_expression (SyntaxTreeToken p_token, unary_expression p_unary_expression, int kind) : base ((uint) ProductionID._unary_expression_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_unary_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_add_op = p_token;
				children[1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_sub_op = p_token;
				children[1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_not_op = p_token;
				children[1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_inv_op = p_token;
				children[1] = m_unary_expression = p_unary_expression;
				break;
			default:
				{
					string[] args = new string[] { "unary_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> pre-increment-expression

		//

		public unary_expression (pre_increment_expression p_pre_increment_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pre_increment_expression = p_pre_increment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> pre-decrement-expression

		//

		public unary_expression (pre_decrement_expression p_pre_decrement_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pre_decrement_expression = p_pre_decrement_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> cast-expression

		//

		public unary_expression (cast_expression p_cast_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_cast_expression = p_cast_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> await-expression

		//

		public unary_expression (await_expression p_await_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_await_expression = p_await_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> pointer-indirection-expression

		//

		public unary_expression (pointer_indirection_expression p_pointer_indirection_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_10)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pointer_indirection_expression = p_pointer_indirection_expression;
		}

		//
		// Constructor associated with the following production(s)
		// unary-expression -> addressof-expression

		//

		public unary_expression (addressof_expression p_addressof_expression) : base ((uint) ProductionID._unary_expression_ID, (uint) production_kind.g_unary_expression_11)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_addressof_expression = p_addressof_expression;
		}

		public unary_expression () { }

		// Copy constructor

		public unary_expression (unary_expression p_unary_expression) : base (p_unary_expression.id, p_unary_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unary_expression.appInfo;
			switch ((production_kind) p_unary_expression.kind)
			{
				case production_kind.g_unary_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_primary_expression = (p_unary_expression.m_primary_expression != null) ? new primary_expression (p_unary_expression.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					break;
				case production_kind.g_unary_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_add_op = (p_unary_expression.m_add_op != null) ? new SyntaxTreeToken (p_unary_expression.m_add_op) : null) != null) m_add_op.parent = this;
					if ((children [1] = m_unary_expression = (p_unary_expression.m_unary_expression != null) ? new unary_expression (p_unary_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				case production_kind.g_unary_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_sub_op = (p_unary_expression.m_sub_op != null) ? new SyntaxTreeToken (p_unary_expression.m_sub_op) : null) != null) m_sub_op.parent = this;
					if ((children [1] = m_unary_expression = (p_unary_expression.m_unary_expression != null) ? new unary_expression (p_unary_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				case production_kind.g_unary_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_not_op = (p_unary_expression.m_not_op != null) ? new SyntaxTreeToken (p_unary_expression.m_not_op) : null) != null) m_not_op.parent = this;
					if ((children [1] = m_unary_expression = (p_unary_expression.m_unary_expression != null) ? new unary_expression (p_unary_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				case production_kind.g_unary_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_inv_op = (p_unary_expression.m_inv_op != null) ? new SyntaxTreeToken (p_unary_expression.m_inv_op) : null) != null) m_inv_op.parent = this;
					if ((children [1] = m_unary_expression = (p_unary_expression.m_unary_expression != null) ? new unary_expression (p_unary_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				case production_kind.g_unary_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pre_increment_expression = (p_unary_expression.m_pre_increment_expression != null) ? new pre_increment_expression (p_unary_expression.m_pre_increment_expression) : null) != null) m_pre_increment_expression.parent = this;
					break;
				case production_kind.g_unary_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pre_decrement_expression = (p_unary_expression.m_pre_decrement_expression != null) ? new pre_decrement_expression (p_unary_expression.m_pre_decrement_expression) : null) != null) m_pre_decrement_expression.parent = this;
					break;
				case production_kind.g_unary_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_cast_expression = (p_unary_expression.m_cast_expression != null) ? new cast_expression (p_unary_expression.m_cast_expression) : null) != null) m_cast_expression.parent = this;
					break;
				case production_kind.g_unary_expression_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_await_expression = (p_unary_expression.m_await_expression != null) ? new await_expression (p_unary_expression.m_await_expression) : null) != null) m_await_expression.parent = this;
					break;
				case production_kind.g_unary_expression_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pointer_indirection_expression = (p_unary_expression.m_pointer_indirection_expression != null) ? new pointer_indirection_expression (p_unary_expression.m_pointer_indirection_expression) : null) != null) m_pointer_indirection_expression.parent = this;
					break;
				case production_kind.g_unary_expression_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_addressof_expression = (p_unary_expression.m_addressof_expression != null) ? new addressof_expression (p_unary_expression.m_addressof_expression) : null) != null) m_addressof_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unary_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unary_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_add_op?.Dispose ();
			m_unary_expression?.Dispose ();
			m_sub_op?.Dispose ();
			m_not_op?.Dispose ();
			m_inv_op?.Dispose ();
			m_pre_increment_expression?.Dispose ();
			m_pre_decrement_expression?.Dispose ();
			m_cast_expression?.Dispose ();
			m_await_expression?.Dispose ();
			m_pointer_indirection_expression?.Dispose ();
			m_addressof_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unary-expression

		// Content changing function(s) associated with production(s) of syntax rule unary-expression

		//
		// Content changing function associated with following production(s)
		// unary-expression -> primary-expression

		//

		public void change(primary_expression p_primary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_primary_expression = p_primary_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> '+' unary-expression

		// unary-expression -> '-' unary-expression

		// unary-expression -> '!' unary-expression

		// unary-expression -> '~' unary-expression

		//

		public void change(SyntaxTreeToken p_token, unary_expression p_unary_expression, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_unary_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_add_op = p_token;
				children [1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_sub_op = p_token;
				children [1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_not_op = p_token;
				children [1] = m_unary_expression = p_unary_expression;
				break;
			case production_kind.g_unary_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_inv_op = p_token;
				children [1] = m_unary_expression = p_unary_expression;
				break;
			default:
				{
					string[] args = new string[] { "unary_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> pre-increment-expression

		//

		public void change(pre_increment_expression p_pre_increment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pre_increment_expression = p_pre_increment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> pre-decrement-expression

		//

		public void change(pre_decrement_expression p_pre_decrement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pre_decrement_expression = p_pre_decrement_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> cast-expression

		//

		public void change(cast_expression p_cast_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_cast_expression = p_cast_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> await-expression

		//

		public void change(await_expression p_await_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_await_expression = p_await_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> pointer-indirection-expression

		//

		public void change(pointer_indirection_expression p_pointer_indirection_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_10;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pointer_indirection_expression = p_pointer_indirection_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unary-expression -> addressof-expression

		//

		public void change(addressof_expression p_addressof_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_unary_expression_11;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_addressof_expression = p_addressof_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unary-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_add_op != null) && m_add_op.checkInclusion (element) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				(m_sub_op != null) && m_sub_op.checkInclusion (element) ||
				(m_not_op != null) && m_not_op.checkInclusion (element) ||
				(m_inv_op != null) && m_inv_op.checkInclusion (element) ||
				(m_pre_increment_expression != null) && m_pre_increment_expression.checkInclusion (element) ||
				(m_pre_decrement_expression != null) && m_pre_decrement_expression.checkInclusion (element) ||
				(m_cast_expression != null) && m_cast_expression.checkInclusion (element) ||
				(m_await_expression != null) && m_await_expression.checkInclusion (element) ||
				(m_pointer_indirection_expression != null) && m_pointer_indirection_expression.checkInclusion (element) ||
				(m_addressof_expression != null) && m_addressof_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unary-expression

		//
		// emit production tree node associated with any production of syntax rule unary-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unary_expression_1:
					// emit syntax tree node associated with production
					// unary-expression: primary-expression

					s += m_primary_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_2:
					// emit syntax tree node associated with production
					// unary-expression: '+' unary-expression

					s += m_add_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_3:
					// emit syntax tree node associated with production
					// unary-expression: '-' unary-expression

					s += m_sub_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_4:
					// emit syntax tree node associated with production
					// unary-expression: '!' unary-expression

					s += m_not_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_5:
					// emit syntax tree node associated with production
					// unary-expression: '~' unary-expression

					s += m_inv_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_6:
					// emit syntax tree node associated with production
					// unary-expression: pre-increment-expression

					s += m_pre_increment_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_7:
					// emit syntax tree node associated with production
					// unary-expression: pre-decrement-expression

					s += m_pre_decrement_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_8:
					// emit syntax tree node associated with production
					// unary-expression: cast-expression

					s += m_cast_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_9:
					// emit syntax tree node associated with production
					// unary-expression: await-expression

					s += m_await_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_10:
					// emit syntax tree node associated with production
					// unary-expression: pointer-indirection-expression

					s += m_pointer_indirection_expression.Emit (depth - 1);
				break;
				case production_kind.g_unary_expression_11:
					// emit syntax tree node associated with production
					// unary-expression: addressof-expression

					s += m_addressof_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unary-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unary_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unary_expression_1:
					// emit syntax tree node associated with production
					// unary-expression: primary-expression

					s += m_primary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_2:
					// emit syntax tree node associated with production
					// unary-expression: '+' unary-expression

					s += "add_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_3:
					// emit syntax tree node associated with production
					// unary-expression: '-' unary-expression

					s += "sub_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_4:
					// emit syntax tree node associated with production
					// unary-expression: '!' unary-expression

					s += "not_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_5:
					// emit syntax tree node associated with production
					// unary-expression: '~' unary-expression

					s += "inv_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_6:
					// emit syntax tree node associated with production
					// unary-expression: pre-increment-expression

					s += m_pre_increment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_7:
					// emit syntax tree node associated with production
					// unary-expression: pre-decrement-expression

					s += m_pre_decrement_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_8:
					// emit syntax tree node associated with production
					// unary-expression: cast-expression

					s += m_cast_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_9:
					// emit syntax tree node associated with production
					// unary-expression: await-expression

					s += m_await_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_10:
					// emit syntax tree node associated with production
					// unary-expression: pointer-indirection-expression

					s += m_pointer_indirection_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unary_expression_11:
					// emit syntax tree node associated with production
					// unary-expression: addressof-expression

					s += m_addressof_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unary-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unary-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unary_expression.production_kind kind = (unary_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unary_expression.production_kind.g_unary_expression_1:
					// traverse syntax tree node associated with production
					// unary-expression: primary-expression

						m_primary_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_2:
					// traverse syntax tree node associated with production
					// unary-expression: '+' unary-expression

						m_add_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_3:
					// traverse syntax tree node associated with production
					// unary-expression: '-' unary-expression

						m_sub_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_4:
					// traverse syntax tree node associated with production
					// unary-expression: '!' unary-expression

						m_not_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_5:
					// traverse syntax tree node associated with production
					// unary-expression: '~' unary-expression

						m_inv_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_6:
					// traverse syntax tree node associated with production
					// unary-expression: pre-increment-expression

						m_pre_increment_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_7:
					// traverse syntax tree node associated with production
					// unary-expression: pre-decrement-expression

						m_pre_decrement_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_8:
					// traverse syntax tree node associated with production
					// unary-expression: cast-expression

						m_cast_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_9:
					// traverse syntax tree node associated with production
					// unary-expression: await-expression

						m_await_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_10:
					// traverse syntax tree node associated with production
					// unary-expression: pointer-indirection-expression

						m_pointer_indirection_expression.Visit (visitor, appData);
				break;
				case unary_expression.production_kind.g_unary_expression_11:
					// traverse syntax tree node associated with production
					// unary-expression: addressof-expression

						m_addressof_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_add_op?.reparent (this);
			m_unary_expression?.reparent (this);
			m_sub_op?.reparent (this);
			m_not_op?.reparent (this);
			m_inv_op?.reparent (this);
			m_pre_increment_expression?.reparent (this);
			m_pre_decrement_expression?.reparent (this);
			m_cast_expression?.reparent (this);
			m_await_expression?.reparent (this);
			m_pointer_indirection_expression?.reparent (this);
			m_addressof_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unary-expression
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_add_op = null;
			m_unary_expression = null;
			m_sub_op = null;
			m_not_op = null;
			m_inv_op = null;
			m_pre_increment_expression = null;
			m_pre_decrement_expression = null;
			m_cast_expression = null;
			m_await_expression = null;
			m_pointer_indirection_expression = null;
			m_addressof_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unary-expression

		// counter of all nodes associated with syntax rule unary-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unary-expression
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_add_op")] public SyntaxTreeToken m_add_op { get; private set; }
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		[DataMember (Name = "m_sub_op")] public SyntaxTreeToken m_sub_op { get; private set; }
		[DataMember (Name = "m_not_op")] public SyntaxTreeToken m_not_op { get; private set; }
		[DataMember (Name = "m_inv_op")] public SyntaxTreeToken m_inv_op { get; private set; }
		[DataMember (Name = "m_pre_increment_expression")] public pre_increment_expression m_pre_increment_expression { get; private set; }
		[DataMember (Name = "m_pre_decrement_expression")] public pre_decrement_expression m_pre_decrement_expression { get; private set; }
		[DataMember (Name = "m_cast_expression")] public cast_expression m_cast_expression { get; private set; }
		[DataMember (Name = "m_await_expression")] public await_expression m_await_expression { get; private set; }
		[DataMember (Name = "m_pointer_indirection_expression")] public pointer_indirection_expression m_pointer_indirection_expression { get; private set; }
		[DataMember (Name = "m_addressof_expression")] public addressof_expression m_addressof_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unary-expression

		// delegate function (callback) prototype associated with syntax rule unary-expression
		public delegate bool unary_expression_Callback (SyntaxTreeCallbackReason reason, unary_expression.production_kind kind, unary_expression p_unary_expression);

		// event associated with syntax rule unary-expression
		public event unary_expression_Callback unary_expression_Event;

		// event trigger associated with syntax rule unary-expression
		public bool Raise_unary_expression_Event (SyntaxTreeCallbackReason reason, unary_expression.production_kind kind, unary_expression p_unary_expression)
		{
			bool? status = unary_expression_Event?.Invoke (reason, kind, p_unary_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unary-expression
		//
		// traverse syntax tree node associated with any production of syntax rule unary-expression
		//

		public void Traverse (unary_expression p_unary_expression)
		{
			if (p_unary_expression.isLocked())
				return;
			p_unary_expression.dolock();
			unary_expression.production_kind kind = (unary_expression.production_kind) p_unary_expression.kind;
			p_unary_expression.turn_reset ();
			if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unary_expression))
			switch (kind)
			{
				case unary_expression.production_kind.g_unary_expression_1:
					// traverse syntax tree node associated with production
					// unary-expression: primary-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_primary_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_2:
					// traverse syntax tree node associated with production
					// unary-expression: '+' unary-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_unary_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_3:
					// traverse syntax tree node associated with production
					// unary-expression: '-' unary-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_unary_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_4:
					// traverse syntax tree node associated with production
					// unary-expression: '!' unary-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_unary_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_5:
					// traverse syntax tree node associated with production
					// unary-expression: '~' unary-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_unary_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_6:
					// traverse syntax tree node associated with production
					// unary-expression: pre-increment-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_pre_increment_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_7:
					// traverse syntax tree node associated with production
					// unary-expression: pre-decrement-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_pre_decrement_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_8:
					// traverse syntax tree node associated with production
					// unary-expression: cast-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_cast_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_9:
					// traverse syntax tree node associated with production
					// unary-expression: await-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_await_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_10:
					// traverse syntax tree node associated with production
					// unary-expression: pointer-indirection-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_pointer_indirection_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_11:
					// traverse syntax tree node associated with production
					// unary-expression: addressof-expression

					if (Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression))
						Traverse (p_unary_expression.m_addressof_expression);
					p_unary_expression.turn_inc ();
					Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unary_expression);
				break;
			}
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unary_expression);
			p_unary_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unary-expression
		//

		public void TraverseCommon (unary_expression p_unary_expression)
		{
			unary_expression.production_kind kind = (unary_expression.production_kind) p_unary_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unary_expression))
			switch (kind)
			{
				case unary_expression.production_kind.g_unary_expression_1:
					// traverse syntax tree node associated with production
					// unary-expression: primary-expression

						TraverseCommon (p_unary_expression.m_primary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_2:
					// traverse syntax tree node associated with production
					// unary-expression: '+' unary-expression

						TraverseCommon (p_unary_expression.m_add_op);
						TraverseCommon (p_unary_expression.m_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_3:
					// traverse syntax tree node associated with production
					// unary-expression: '-' unary-expression

						TraverseCommon (p_unary_expression.m_sub_op);
						TraverseCommon (p_unary_expression.m_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_4:
					// traverse syntax tree node associated with production
					// unary-expression: '!' unary-expression

						TraverseCommon (p_unary_expression.m_not_op);
						TraverseCommon (p_unary_expression.m_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_5:
					// traverse syntax tree node associated with production
					// unary-expression: '~' unary-expression

						TraverseCommon (p_unary_expression.m_inv_op);
						TraverseCommon (p_unary_expression.m_unary_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_6:
					// traverse syntax tree node associated with production
					// unary-expression: pre-increment-expression

						TraverseCommon (p_unary_expression.m_pre_increment_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_7:
					// traverse syntax tree node associated with production
					// unary-expression: pre-decrement-expression

						TraverseCommon (p_unary_expression.m_pre_decrement_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_8:
					// traverse syntax tree node associated with production
					// unary-expression: cast-expression

						TraverseCommon (p_unary_expression.m_cast_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_9:
					// traverse syntax tree node associated with production
					// unary-expression: await-expression

						TraverseCommon (p_unary_expression.m_await_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_10:
					// traverse syntax tree node associated with production
					// unary-expression: pointer-indirection-expression

						TraverseCommon (p_unary_expression.m_pointer_indirection_expression);
				break;
				case unary_expression.production_kind.g_unary_expression_11:
					// traverse syntax tree node associated with production
					// unary-expression: addressof-expression

						TraverseCommon (p_unary_expression.m_addressof_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unary_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unary-expression

		//
		// create syntax tree node associated with production
		// unary-expression: primary-expression

		//

		public unary_expression unary_expression_1 (primary_expression p_primary_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_primary_expression);
			p_primary_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_1, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: '+' unary-expression

		//

		public unary_expression unary_expression_2 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_token, p_unary_expression, 2);
			p_token.parent = p_unary_expression_ref;
			p_unary_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_2, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: '-' unary-expression

		//

		public unary_expression unary_expression_3 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_token, p_unary_expression, 3);
			p_token.parent = p_unary_expression_ref;
			p_unary_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_3, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: '!' unary-expression

		//

		public unary_expression unary_expression_4 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_token, p_unary_expression, 4);
			p_token.parent = p_unary_expression_ref;
			p_unary_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_4, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: '~' unary-expression

		//

		public unary_expression unary_expression_5 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_token, p_unary_expression, 5);
			p_token.parent = p_unary_expression_ref;
			p_unary_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_5, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: pre-increment-expression

		//

		public unary_expression unary_expression_6 (pre_increment_expression p_pre_increment_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_pre_increment_expression);
			p_pre_increment_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_6, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: pre-decrement-expression

		//

		public unary_expression unary_expression_7 (pre_decrement_expression p_pre_decrement_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_pre_decrement_expression);
			p_pre_decrement_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_7, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: cast-expression

		//

		public unary_expression unary_expression_8 (cast_expression p_cast_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_cast_expression);
			p_cast_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_8, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: await-expression

		//

		public unary_expression unary_expression_9 (await_expression p_await_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_await_expression);
			p_await_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_9, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: pointer-indirection-expression

		//

		public unary_expression unary_expression_10 (pointer_indirection_expression p_pointer_indirection_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_pointer_indirection_expression);
			p_pointer_indirection_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_10, p_unary_expression_ref);
			return p_unary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// unary-expression: addressof-expression

		//

		public unary_expression unary_expression_11 (addressof_expression p_addressof_expression)
		{
			unary_expression p_unary_expression_ref = new unary_expression(p_addressof_expression);
			p_addressof_expression.parent = p_unary_expression_ref;
			Raise_unary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unary_expression.production_kind.g_unary_expression_11, p_unary_expression_ref);
			return p_unary_expression_ref;
		}
		#endregion
	};
}
