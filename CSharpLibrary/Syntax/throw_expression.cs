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
	// class associated with syntax rule throw-expression
	//

	[DataContract]
	public class	throw_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule throw-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule throw-expression
		{
			g_throw_expression_1 = 1,	// throw null-coalescing-expression

		};
		#endregion
		#region production markers associated with the syntax rule throw-expression

		// markers associated with production: throw-expression -> throw null-coalescing-expression

		public enum production_marker_1 : ushort
		{
			m_null_coalescing_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule throw-expression

		// Constructor declaration(s) associated with production(s) of syntax rule throw-expression

		//
		// Constructor associated with the following production(s)
		// throw-expression -> throw null-coalescing-expression

		//

		public throw_expression (SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression) : base ((uint) ProductionID._throw_expression_ID, (uint) production_kind.g_throw_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_throw = p_token;
			children[1] = m_null_coalescing_expression = p_null_coalescing_expression;
		}

		public throw_expression () { }

		// Copy constructor

		public throw_expression (throw_expression p_throw_expression) : base (p_throw_expression.id, p_throw_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_throw_expression.appInfo;
			switch ((production_kind) p_throw_expression.kind)
			{
				case production_kind.g_throw_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_throw = (p_throw_expression.m_throw != null) ? new SyntaxTreeToken (p_throw_expression.m_throw) : null) != null) m_throw.parent = this;
					if ((children [1] = m_null_coalescing_expression = (p_throw_expression.m_null_coalescing_expression != null) ? new null_coalescing_expression (p_throw_expression.m_null_coalescing_expression) : null) != null) m_null_coalescing_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "throw_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new throw_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_throw?.Dispose ();
			m_null_coalescing_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule throw-expression

		// Content changing function(s) associated with production(s) of syntax rule throw-expression

		//
		// Content changing function associated with following production(s)
		// throw-expression -> throw null-coalescing-expression

		//

		public void change(SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_throw_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_throw = p_token;
			children [1] = m_null_coalescing_expression = p_null_coalescing_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule throw-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_throw != null) && m_throw.checkInclusion (element) ||
				(m_null_coalescing_expression != null) && m_null_coalescing_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule throw-expression

		//
		// emit production tree node associated with any production of syntax rule throw-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_throw_expression_1:
					// emit syntax tree node associated with production
					// throw-expression: throw null-coalescing-expression

					s += m_throw.Emit (depth - 1);
					s += " ";
					s += m_null_coalescing_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule throw-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "throw_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_throw_expression_1:
					// emit syntax tree node associated with production
					// throw-expression: throw null-coalescing-expression

					s += "throw";
					s += ' ';
					s += m_null_coalescing_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule throw-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule throw-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			throw_expression.production_kind kind = (throw_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case throw_expression.production_kind.g_throw_expression_1:
					// traverse syntax tree node associated with production
					// throw-expression: throw null-coalescing-expression

						m_throw.Visit (visitor, appData);
						m_null_coalescing_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_throw?.reparent (this);
			m_null_coalescing_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule throw-expression
		//

		public void _init ()
		{
			m_throw = null;
			m_null_coalescing_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule throw-expression

		// counter of all nodes associated with syntax rule throw-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule throw-expression
		[DataMember (Name = "m_throw")] public SyntaxTreeToken m_throw { get; private set; }
		[DataMember (Name = "m_null_coalescing_expression")] public null_coalescing_expression m_null_coalescing_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule throw-expression

		// delegate function (callback) prototype associated with syntax rule throw-expression
		public delegate bool throw_expression_Callback (SyntaxTreeCallbackReason reason, throw_expression.production_kind kind, throw_expression p_throw_expression);

		// event associated with syntax rule throw-expression
		public event throw_expression_Callback throw_expression_Event;

		// event trigger associated with syntax rule throw-expression
		public bool Raise_throw_expression_Event (SyntaxTreeCallbackReason reason, throw_expression.production_kind kind, throw_expression p_throw_expression)
		{
			bool? status = throw_expression_Event?.Invoke (reason, kind, p_throw_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule throw-expression
		//
		// traverse syntax tree node associated with any production of syntax rule throw-expression
		//

		public void Traverse (throw_expression p_throw_expression)
		{
			if (p_throw_expression.isLocked())
				return;
			p_throw_expression.dolock();
			throw_expression.production_kind kind = (throw_expression.production_kind) p_throw_expression.kind;
			p_throw_expression.turn_reset ();
			if (Raise_throw_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_throw_expression))
			switch (kind)
			{
				case throw_expression.production_kind.g_throw_expression_1:
					// traverse syntax tree node associated with production
					// throw-expression: throw null-coalescing-expression

					if (Raise_throw_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_throw_expression))
						Traverse (p_throw_expression.m_null_coalescing_expression);
					p_throw_expression.turn_inc ();
					Raise_throw_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_throw_expression);
				break;
			}
			Raise_throw_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_throw_expression);
			p_throw_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule throw-expression
		//

		public void TraverseCommon (throw_expression p_throw_expression)
		{
			throw_expression.production_kind kind = (throw_expression.production_kind) p_throw_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_throw_expression))
			switch (kind)
			{
				case throw_expression.production_kind.g_throw_expression_1:
					// traverse syntax tree node associated with production
					// throw-expression: throw null-coalescing-expression

						TraverseCommon (p_throw_expression.m_throw);
						TraverseCommon (p_throw_expression.m_null_coalescing_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_throw_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule throw-expression

		//
		// create syntax tree node associated with production
		// throw-expression: throw null-coalescing-expression

		//

		public throw_expression throw_expression_1 (SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression)
		{
			throw_expression p_throw_expression_ref = new throw_expression(p_token, p_null_coalescing_expression);
			p_token.parent = p_throw_expression_ref;
			p_null_coalescing_expression.parent = p_throw_expression_ref;
			Raise_throw_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, throw_expression.production_kind.g_throw_expression_1, p_throw_expression_ref);
			return p_throw_expression_ref;
		}
		#endregion
	};
}
