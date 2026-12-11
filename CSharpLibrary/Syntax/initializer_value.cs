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
	// class associated with syntax rule initializer-value
	//

	[DataContract]
	public class	initializer_value : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule initializer-value
		public enum production_kind : ushort	// enumerated production(s) of syntax rule initializer-value
		{
			g_initializer_value_1 = 1,	// expression

			g_initializer_value_2 = 2,	// object-or-collection-initializer

		};
		#endregion
		#region production markers associated with the syntax rule initializer-value

		// markers associated with production: initializer-value -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: initializer-value -> object-or-collection-initializer

		public enum production_marker_2 : ushort
		{
			m_object_or_collection_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule initializer-value

		// Constructor declaration(s) associated with production(s) of syntax rule initializer-value

		//
		// Constructor associated with the following production(s)
		// initializer-value -> expression

		//

		public initializer_value (expression p_expression) : base ((uint) ProductionID._initializer_value_ID, (uint) production_kind.g_initializer_value_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// initializer-value -> object-or-collection-initializer

		//

		public initializer_value (object_or_collection_initializer p_object_or_collection_initializer) : base ((uint) ProductionID._initializer_value_ID, (uint) production_kind.g_initializer_value_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_object_or_collection_initializer = p_object_or_collection_initializer;
		}

		public initializer_value () { }

		// Copy constructor

		public initializer_value (initializer_value p_initializer_value) : base (p_initializer_value.id, p_initializer_value.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_initializer_value.appInfo;
			switch ((production_kind) p_initializer_value.kind)
			{
				case production_kind.g_initializer_value_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_initializer_value.m_expression != null) ? new expression (p_initializer_value.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_initializer_value_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object_or_collection_initializer = (p_initializer_value.m_object_or_collection_initializer != null) ? new object_or_collection_initializer (p_initializer_value.m_object_or_collection_initializer) : null) != null) m_object_or_collection_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "initializer_value" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new initializer_value (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_object_or_collection_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule initializer-value

		// Content changing function(s) associated with production(s) of syntax rule initializer-value

		//
		// Content changing function associated with following production(s)
		// initializer-value -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_initializer_value_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// initializer-value -> object-or-collection-initializer

		//

		public void change(object_or_collection_initializer p_object_or_collection_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_initializer_value_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_object_or_collection_initializer = p_object_or_collection_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule initializer-value
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_object_or_collection_initializer != null) && m_object_or_collection_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule initializer-value

		//
		// emit production tree node associated with any production of syntax rule initializer-value
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_initializer_value_1:
					// emit syntax tree node associated with production
					// initializer-value: expression

					s += m_expression.Emit (depth - 1);
				break;
				case production_kind.g_initializer_value_2:
					// emit syntax tree node associated with production
					// initializer-value: object-or-collection-initializer

					s += m_object_or_collection_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule initializer-value
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "initializer_value (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_initializer_value_1:
					// emit syntax tree node associated with production
					// initializer-value: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_initializer_value_2:
					// emit syntax tree node associated with production
					// initializer-value: object-or-collection-initializer

					s += m_object_or_collection_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule initializer-value

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule initializer-value with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			initializer_value.production_kind kind = (initializer_value.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case initializer_value.production_kind.g_initializer_value_1:
					// traverse syntax tree node associated with production
					// initializer-value: expression

						m_expression.Visit (visitor, appData);
				break;
				case initializer_value.production_kind.g_initializer_value_2:
					// traverse syntax tree node associated with production
					// initializer-value: object-or-collection-initializer

						m_object_or_collection_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
			m_object_or_collection_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule initializer-value
		//

		public void _init ()
		{
			m_expression = null;
			m_object_or_collection_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule initializer-value

		// counter of all nodes associated with syntax rule initializer-value
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule initializer-value
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_object_or_collection_initializer")] public object_or_collection_initializer m_object_or_collection_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule initializer-value

		// delegate function (callback) prototype associated with syntax rule initializer-value
		public delegate bool initializer_value_Callback (SyntaxTreeCallbackReason reason, initializer_value.production_kind kind, initializer_value p_initializer_value);

		// event associated with syntax rule initializer-value
		public event initializer_value_Callback initializer_value_Event;

		// event trigger associated with syntax rule initializer-value
		public bool Raise_initializer_value_Event (SyntaxTreeCallbackReason reason, initializer_value.production_kind kind, initializer_value p_initializer_value)
		{
			bool? status = initializer_value_Event?.Invoke (reason, kind, p_initializer_value);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule initializer-value
		//
		// traverse syntax tree node associated with any production of syntax rule initializer-value
		//

		public void Traverse (initializer_value p_initializer_value)
		{
			if (p_initializer_value.isLocked())
				return;
			p_initializer_value.dolock();
			initializer_value.production_kind kind = (initializer_value.production_kind) p_initializer_value.kind;
			p_initializer_value.turn_reset ();
			if (Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_initializer_value))
			switch (kind)
			{
				case initializer_value.production_kind.g_initializer_value_1:
					// traverse syntax tree node associated with production
					// initializer-value: expression

					if (Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_value))
						Traverse (p_initializer_value.m_expression);
					p_initializer_value.turn_inc ();
					Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_value);
				break;
				case initializer_value.production_kind.g_initializer_value_2:
					// traverse syntax tree node associated with production
					// initializer-value: object-or-collection-initializer

					if (Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_value))
						Traverse (p_initializer_value.m_object_or_collection_initializer);
					p_initializer_value.turn_inc ();
					Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_value);
				break;
			}
			Raise_initializer_value_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_initializer_value);
			p_initializer_value.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule initializer-value
		//

		public void TraverseCommon (initializer_value p_initializer_value)
		{
			initializer_value.production_kind kind = (initializer_value.production_kind) p_initializer_value.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_initializer_value))
			switch (kind)
			{
				case initializer_value.production_kind.g_initializer_value_1:
					// traverse syntax tree node associated with production
					// initializer-value: expression

						TraverseCommon (p_initializer_value.m_expression);
				break;
				case initializer_value.production_kind.g_initializer_value_2:
					// traverse syntax tree node associated with production
					// initializer-value: object-or-collection-initializer

						TraverseCommon (p_initializer_value.m_object_or_collection_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_initializer_value);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule initializer-value

		//
		// create syntax tree node associated with production
		// initializer-value: expression

		//

		public initializer_value initializer_value_1 (expression p_expression)
		{
			initializer_value p_initializer_value_ref = new initializer_value(p_expression);
			p_expression.parent = p_initializer_value_ref;
			Raise_initializer_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, initializer_value.production_kind.g_initializer_value_1, p_initializer_value_ref);
			return p_initializer_value_ref;
		}

		//
		// create syntax tree node associated with production
		// initializer-value: object-or-collection-initializer

		//

		public initializer_value initializer_value_2 (object_or_collection_initializer p_object_or_collection_initializer)
		{
			initializer_value p_initializer_value_ref = new initializer_value(p_object_or_collection_initializer);
			p_object_or_collection_initializer.parent = p_initializer_value_ref;
			Raise_initializer_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, initializer_value.production_kind.g_initializer_value_2, p_initializer_value_ref);
			return p_initializer_value_ref;
		}
		#endregion
	};
}
