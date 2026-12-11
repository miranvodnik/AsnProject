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
	// class associated with syntax rule constant-expression
	//

	[DataContract]
	public class	constant_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-expression
		{
			g_constant_expression_1 = 1,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule constant-expression

		// markers associated with production: constant-expression -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-expression

		// Constructor declaration(s) associated with production(s) of syntax rule constant-expression

		//
		// Constructor associated with the following production(s)
		// constant-expression -> expression

		//

		public constant_expression (expression p_expression) : base ((uint) ProductionID._constant_expression_ID, (uint) production_kind.g_constant_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public constant_expression () { }

		// Copy constructor

		public constant_expression (constant_expression p_constant_expression) : base (p_constant_expression.id, p_constant_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_expression.appInfo;
			switch ((production_kind) p_constant_expression.kind)
			{
				case production_kind.g_constant_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_constant_expression.m_expression != null) ? new expression (p_constant_expression.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-expression

		// Content changing function(s) associated with production(s) of syntax rule constant-expression

		//
		// Content changing function associated with following production(s)
		// constant-expression -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-expression

		//
		// emit production tree node associated with any production of syntax rule constant-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constant_expression_1:
					// emit syntax tree node associated with production
					// constant-expression: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constant_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constant_expression_1:
					// emit syntax tree node associated with production
					// constant-expression: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constant_expression.production_kind kind = (constant_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constant_expression.production_kind.g_constant_expression_1:
					// traverse syntax tree node associated with production
					// constant-expression: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constant-expression
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-expression

		// counter of all nodes associated with syntax rule constant-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-expression
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-expression

		// delegate function (callback) prototype associated with syntax rule constant-expression
		public delegate bool constant_expression_Callback (SyntaxTreeCallbackReason reason, constant_expression.production_kind kind, constant_expression p_constant_expression);

		// event associated with syntax rule constant-expression
		public event constant_expression_Callback constant_expression_Event;

		// event trigger associated with syntax rule constant-expression
		public bool Raise_constant_expression_Event (SyntaxTreeCallbackReason reason, constant_expression.production_kind kind, constant_expression p_constant_expression)
		{
			bool? status = constant_expression_Event?.Invoke (reason, kind, p_constant_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-expression
		//
		// traverse syntax tree node associated with any production of syntax rule constant-expression
		//

		public void Traverse (constant_expression p_constant_expression)
		{
			if (p_constant_expression.isLocked())
				return;
			p_constant_expression.dolock();
			constant_expression.production_kind kind = (constant_expression.production_kind) p_constant_expression.kind;
			p_constant_expression.turn_reset ();
			if (Raise_constant_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constant_expression))
			switch (kind)
			{
				case constant_expression.production_kind.g_constant_expression_1:
					// traverse syntax tree node associated with production
					// constant-expression: expression

					if (Raise_constant_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_expression))
						Traverse (p_constant_expression.m_expression);
					p_constant_expression.turn_inc ();
					Raise_constant_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_expression);
				break;
			}
			Raise_constant_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constant_expression);
			p_constant_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-expression
		//

		public void TraverseCommon (constant_expression p_constant_expression)
		{
			constant_expression.production_kind kind = (constant_expression.production_kind) p_constant_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constant_expression))
			switch (kind)
			{
				case constant_expression.production_kind.g_constant_expression_1:
					// traverse syntax tree node associated with production
					// constant-expression: expression

						TraverseCommon (p_constant_expression.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constant_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-expression

		//
		// create syntax tree node associated with production
		// constant-expression: expression

		//

		public constant_expression constant_expression_1 (expression p_expression)
		{
			constant_expression p_constant_expression_ref = new constant_expression(p_expression);
			p_expression.parent = p_constant_expression_ref;
			Raise_constant_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_expression.production_kind.g_constant_expression_1, p_constant_expression_ref);
			return p_constant_expression_ref;
		}
		#endregion
	};
}
