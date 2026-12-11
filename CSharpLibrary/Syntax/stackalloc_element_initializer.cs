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
	// class associated with syntax rule stackalloc-element-initializer
	//

	[DataContract]
	public class	stackalloc_element_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule stackalloc-element-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule stackalloc-element-initializer
		{
			g_stackalloc_element_initializer_1 = 1,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule stackalloc-element-initializer

		// markers associated with production: stackalloc-element-initializer -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule stackalloc-element-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule stackalloc-element-initializer

		//
		// Constructor associated with the following production(s)
		// stackalloc-element-initializer -> expression

		//

		public stackalloc_element_initializer (expression p_expression) : base ((uint) ProductionID._stackalloc_element_initializer_ID, (uint) production_kind.g_stackalloc_element_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public stackalloc_element_initializer () { }

		// Copy constructor

		public stackalloc_element_initializer (stackalloc_element_initializer p_stackalloc_element_initializer) : base (p_stackalloc_element_initializer.id, p_stackalloc_element_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_stackalloc_element_initializer.appInfo;
			switch ((production_kind) p_stackalloc_element_initializer.kind)
			{
				case production_kind.g_stackalloc_element_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_stackalloc_element_initializer.m_expression != null) ? new expression (p_stackalloc_element_initializer.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "stackalloc_element_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new stackalloc_element_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule stackalloc-element-initializer

		// Content changing function(s) associated with production(s) of syntax rule stackalloc-element-initializer

		//
		// Content changing function associated with following production(s)
		// stackalloc-element-initializer -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_element_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule stackalloc-element-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule stackalloc-element-initializer

		//
		// emit production tree node associated with any production of syntax rule stackalloc-element-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_stackalloc_element_initializer_1:
					// emit syntax tree node associated with production
					// stackalloc-element-initializer: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule stackalloc-element-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "stackalloc_element_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_stackalloc_element_initializer_1:
					// emit syntax tree node associated with production
					// stackalloc-element-initializer: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule stackalloc-element-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			stackalloc_element_initializer.production_kind kind = (stackalloc_element_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case stackalloc_element_initializer.production_kind.g_stackalloc_element_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-element-initializer: expression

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
		// initialize object associated with syntax rule stackalloc-element-initializer
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule stackalloc-element-initializer

		// counter of all nodes associated with syntax rule stackalloc-element-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule stackalloc-element-initializer
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule stackalloc-element-initializer

		// delegate function (callback) prototype associated with syntax rule stackalloc-element-initializer
		public delegate bool stackalloc_element_initializer_Callback (SyntaxTreeCallbackReason reason, stackalloc_element_initializer.production_kind kind, stackalloc_element_initializer p_stackalloc_element_initializer);

		// event associated with syntax rule stackalloc-element-initializer
		public event stackalloc_element_initializer_Callback stackalloc_element_initializer_Event;

		// event trigger associated with syntax rule stackalloc-element-initializer
		public bool Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason reason, stackalloc_element_initializer.production_kind kind, stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			bool? status = stackalloc_element_initializer_Event?.Invoke (reason, kind, p_stackalloc_element_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule stackalloc-element-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer
		//

		public void Traverse (stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			if (p_stackalloc_element_initializer.isLocked())
				return;
			p_stackalloc_element_initializer.dolock();
			stackalloc_element_initializer.production_kind kind = (stackalloc_element_initializer.production_kind) p_stackalloc_element_initializer.kind;
			p_stackalloc_element_initializer.turn_reset ();
			if (Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_stackalloc_element_initializer))
			switch (kind)
			{
				case stackalloc_element_initializer.production_kind.g_stackalloc_element_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-element-initializer: expression

					if (Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_element_initializer))
						Traverse (p_stackalloc_element_initializer.m_expression);
					p_stackalloc_element_initializer.turn_inc ();
					Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_element_initializer);
				break;
			}
			Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_stackalloc_element_initializer);
			p_stackalloc_element_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-element-initializer
		//

		public void TraverseCommon (stackalloc_element_initializer p_stackalloc_element_initializer)
		{
			stackalloc_element_initializer.production_kind kind = (stackalloc_element_initializer.production_kind) p_stackalloc_element_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_stackalloc_element_initializer))
			switch (kind)
			{
				case stackalloc_element_initializer.production_kind.g_stackalloc_element_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-element-initializer: expression

						TraverseCommon (p_stackalloc_element_initializer.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_stackalloc_element_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule stackalloc-element-initializer

		//
		// create syntax tree node associated with production
		// stackalloc-element-initializer: expression

		//

		public stackalloc_element_initializer stackalloc_element_initializer_1 (expression p_expression)
		{
			stackalloc_element_initializer p_stackalloc_element_initializer_ref = new stackalloc_element_initializer(p_expression);
			p_expression.parent = p_stackalloc_element_initializer_ref;
			Raise_stackalloc_element_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_element_initializer.production_kind.g_stackalloc_element_initializer_1, p_stackalloc_element_initializer_ref);
			return p_stackalloc_element_initializer_ref;
		}
		#endregion
	};
}
