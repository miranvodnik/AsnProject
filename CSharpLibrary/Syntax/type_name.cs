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
	// class associated with syntax rule type-name
	//

	[DataContract]
	public class	type_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-name
		{
			g_type_name_1 = 1,	// namespace-or-type-name

		};
		#endregion
		#region production markers associated with the syntax rule type-name

		// markers associated with production: type-name -> namespace-or-type-name

		public enum production_marker_1 : ushort
		{
			m_namespace_or_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-name

		// Constructor declaration(s) associated with production(s) of syntax rule type-name

		//
		// Constructor associated with the following production(s)
		// type-name -> namespace-or-type-name

		//

		public type_name (namespace_or_type_name p_namespace_or_type_name) : base ((uint) ProductionID._type_name_ID, (uint) production_kind.g_type_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_namespace_or_type_name = p_namespace_or_type_name;
		}

		public type_name () { }

		// Copy constructor

		public type_name (type_name p_type_name) : base (p_type_name.id, p_type_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_name.appInfo;
			switch ((production_kind) p_type_name.kind)
			{
				case production_kind.g_type_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_namespace_or_type_name = (p_type_name.m_namespace_or_type_name != null) ? new namespace_or_type_name (p_type_name.m_namespace_or_type_name) : null) != null) m_namespace_or_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_namespace_or_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-name

		// Content changing function(s) associated with production(s) of syntax rule type-name

		//
		// Content changing function associated with following production(s)
		// type-name -> namespace-or-type-name

		//

		public void change(namespace_or_type_name p_namespace_or_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_namespace_or_type_name = p_namespace_or_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_namespace_or_type_name != null) && m_namespace_or_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-name

		//
		// emit production tree node associated with any production of syntax rule type-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_name_1:
					// emit syntax tree node associated with production
					// type-name: namespace-or-type-name

					s += m_namespace_or_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_name_1:
					// emit syntax tree node associated with production
					// type-name: namespace-or-type-name

					s += m_namespace_or_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_name.production_kind kind = (type_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_name.production_kind.g_type_name_1:
					// traverse syntax tree node associated with production
					// type-name: namespace-or-type-name

						m_namespace_or_type_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_namespace_or_type_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-name
		//

		public void _init ()
		{
			m_namespace_or_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-name

		// counter of all nodes associated with syntax rule type-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-name
		[DataMember (Name = "m_namespace_or_type_name")] public namespace_or_type_name m_namespace_or_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-name

		// delegate function (callback) prototype associated with syntax rule type-name
		public delegate bool type_name_Callback (SyntaxTreeCallbackReason reason, type_name.production_kind kind, type_name p_type_name);

		// event associated with syntax rule type-name
		public event type_name_Callback type_name_Event;

		// event trigger associated with syntax rule type-name
		public bool Raise_type_name_Event (SyntaxTreeCallbackReason reason, type_name.production_kind kind, type_name p_type_name)
		{
			bool? status = type_name_Event?.Invoke (reason, kind, p_type_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-name
		//
		// traverse syntax tree node associated with any production of syntax rule type-name
		//

		public void Traverse (type_name p_type_name)
		{
			if (p_type_name.isLocked())
				return;
			p_type_name.dolock();
			type_name.production_kind kind = (type_name.production_kind) p_type_name.kind;
			p_type_name.turn_reset ();
			if (Raise_type_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_name))
			switch (kind)
			{
				case type_name.production_kind.g_type_name_1:
					// traverse syntax tree node associated with production
					// type-name: namespace-or-type-name

					if (Raise_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_name))
						Traverse (p_type_name.m_namespace_or_type_name);
					p_type_name.turn_inc ();
					Raise_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_name);
				break;
			}
			Raise_type_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_name);
			p_type_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-name
		//

		public void TraverseCommon (type_name p_type_name)
		{
			type_name.production_kind kind = (type_name.production_kind) p_type_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_name))
			switch (kind)
			{
				case type_name.production_kind.g_type_name_1:
					// traverse syntax tree node associated with production
					// type-name: namespace-or-type-name

						TraverseCommon (p_type_name.m_namespace_or_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-name

		//
		// create syntax tree node associated with production
		// type-name: namespace-or-type-name

		//

		public type_name type_name_1 (namespace_or_type_name p_namespace_or_type_name)
		{
			type_name p_type_name_ref = new type_name(p_namespace_or_type_name);
			p_namespace_or_type_name.parent = p_type_name_ref;
			Raise_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_name.production_kind.g_type_name_1, p_type_name_ref);
			return p_type_name_ref;
		}
		#endregion
	};
}
