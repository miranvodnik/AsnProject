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
	// class associated with syntax rule sizeof-expression
	//

	[DataContract]
	public class	sizeof_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule sizeof-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule sizeof-expression
		{
			g_sizeof_expression_1 = 1,	// sizeof '(' unmanaged-type ')'

		};
		#endregion
		#region production markers associated with the syntax rule sizeof-expression

		// markers associated with production: sizeof-expression -> sizeof '(' unmanaged-type ')'

		public enum production_marker_1 : ushort
		{
			m_unmanaged_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule sizeof-expression

		// Constructor declaration(s) associated with production(s) of syntax rule sizeof-expression

		//
		// Constructor associated with the following production(s)
		// sizeof-expression -> sizeof '(' unmanaged-type ')'

		//

		public sizeof_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._sizeof_expression_ID, (uint) production_kind.g_sizeof_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_sizeof = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_unmanaged_type = p_unmanaged_type;
			children[3] = m_rrb = p_token_2;
		}

		public sizeof_expression () { }

		// Copy constructor

		public sizeof_expression (sizeof_expression p_sizeof_expression) : base (p_sizeof_expression.id, p_sizeof_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_sizeof_expression.appInfo;
			switch ((production_kind) p_sizeof_expression.kind)
			{
				case production_kind.g_sizeof_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_sizeof = (p_sizeof_expression.m_sizeof != null) ? new SyntaxTreeToken (p_sizeof_expression.m_sizeof) : null) != null) m_sizeof.parent = this;
					if ((children [1] = m_lrb = (p_sizeof_expression.m_lrb != null) ? new SyntaxTreeToken (p_sizeof_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_unmanaged_type = (p_sizeof_expression.m_unmanaged_type != null) ? new unmanaged_type (p_sizeof_expression.m_unmanaged_type) : null) != null) m_unmanaged_type.parent = this;
					if ((children [3] = m_rrb = (p_sizeof_expression.m_rrb != null) ? new SyntaxTreeToken (p_sizeof_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "sizeof_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new sizeof_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_sizeof?.Dispose ();
			m_lrb?.Dispose ();
			m_unmanaged_type?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule sizeof-expression

		// Content changing function(s) associated with production(s) of syntax rule sizeof-expression

		//
		// Content changing function associated with following production(s)
		// sizeof-expression -> sizeof '(' unmanaged-type ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_sizeof_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_sizeof = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_unmanaged_type = p_unmanaged_type;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule sizeof-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_sizeof != null) && m_sizeof.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_unmanaged_type != null) && m_unmanaged_type.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule sizeof-expression

		//
		// emit production tree node associated with any production of syntax rule sizeof-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_sizeof_expression_1:
					// emit syntax tree node associated with production
					// sizeof-expression: sizeof '(' unmanaged-type ')'

					s += m_sizeof.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_unmanaged_type.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule sizeof-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "sizeof_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_sizeof_expression_1:
					// emit syntax tree node associated with production
					// sizeof-expression: sizeof '(' unmanaged-type ')'

					s += "sizeof";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_unmanaged_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule sizeof-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule sizeof-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			sizeof_expression.production_kind kind = (sizeof_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case sizeof_expression.production_kind.g_sizeof_expression_1:
					// traverse syntax tree node associated with production
					// sizeof-expression: sizeof '(' unmanaged-type ')'

						m_sizeof.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_unmanaged_type.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_sizeof?.reparent (this);
			m_lrb?.reparent (this);
			m_unmanaged_type?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule sizeof-expression
		//

		public void _init ()
		{
			m_sizeof = null;
			m_lrb = null;
			m_unmanaged_type = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule sizeof-expression

		// counter of all nodes associated with syntax rule sizeof-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule sizeof-expression
		[DataMember (Name = "m_sizeof")] public SyntaxTreeToken m_sizeof { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_unmanaged_type")] public unmanaged_type m_unmanaged_type { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule sizeof-expression

		// delegate function (callback) prototype associated with syntax rule sizeof-expression
		public delegate bool sizeof_expression_Callback (SyntaxTreeCallbackReason reason, sizeof_expression.production_kind kind, sizeof_expression p_sizeof_expression);

		// event associated with syntax rule sizeof-expression
		public event sizeof_expression_Callback sizeof_expression_Event;

		// event trigger associated with syntax rule sizeof-expression
		public bool Raise_sizeof_expression_Event (SyntaxTreeCallbackReason reason, sizeof_expression.production_kind kind, sizeof_expression p_sizeof_expression)
		{
			bool? status = sizeof_expression_Event?.Invoke (reason, kind, p_sizeof_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule sizeof-expression
		//
		// traverse syntax tree node associated with any production of syntax rule sizeof-expression
		//

		public void Traverse (sizeof_expression p_sizeof_expression)
		{
			if (p_sizeof_expression.isLocked())
				return;
			p_sizeof_expression.dolock();
			sizeof_expression.production_kind kind = (sizeof_expression.production_kind) p_sizeof_expression.kind;
			p_sizeof_expression.turn_reset ();
			if (Raise_sizeof_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_sizeof_expression))
			switch (kind)
			{
				case sizeof_expression.production_kind.g_sizeof_expression_1:
					// traverse syntax tree node associated with production
					// sizeof-expression: sizeof '(' unmanaged-type ')'

					if (Raise_sizeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_sizeof_expression))
						Traverse (p_sizeof_expression.m_unmanaged_type);
					p_sizeof_expression.turn_inc ();
					Raise_sizeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_sizeof_expression);
				break;
			}
			Raise_sizeof_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_sizeof_expression);
			p_sizeof_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule sizeof-expression
		//

		public void TraverseCommon (sizeof_expression p_sizeof_expression)
		{
			sizeof_expression.production_kind kind = (sizeof_expression.production_kind) p_sizeof_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_sizeof_expression))
			switch (kind)
			{
				case sizeof_expression.production_kind.g_sizeof_expression_1:
					// traverse syntax tree node associated with production
					// sizeof-expression: sizeof '(' unmanaged-type ')'

						TraverseCommon (p_sizeof_expression.m_sizeof);
						TraverseCommon (p_sizeof_expression.m_lrb);
						TraverseCommon (p_sizeof_expression.m_unmanaged_type);
						TraverseCommon (p_sizeof_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_sizeof_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule sizeof-expression

		//
		// create syntax tree node associated with production
		// sizeof-expression: sizeof '(' unmanaged-type ')'

		//

		public sizeof_expression sizeof_expression_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_2)
		{
			sizeof_expression p_sizeof_expression_ref = new sizeof_expression(p_token, p_token_1, p_unmanaged_type, p_token_2);
			p_token.parent = p_sizeof_expression_ref;
			p_token_1.parent = p_sizeof_expression_ref;
			p_unmanaged_type.parent = p_sizeof_expression_ref;
			p_token_2.parent = p_sizeof_expression_ref;
			Raise_sizeof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, sizeof_expression.production_kind.g_sizeof_expression_1, p_sizeof_expression_ref);
			return p_sizeof_expression_ref;
		}
		#endregion
	};
}
