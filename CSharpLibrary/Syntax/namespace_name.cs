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
	// class associated with syntax rule namespace-name
	//

	[DataContract]
	public class	namespace_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-name
		{
			g_namespace_name_1 = 1,	// namespace-or-type-name

		};
		#endregion
		#region production markers associated with the syntax rule namespace-name

		// markers associated with production: namespace-name -> namespace-or-type-name

		public enum production_marker_1 : ushort
		{
			m_namespace_or_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-name

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-name

		//
		// Constructor associated with the following production(s)
		// namespace-name -> namespace-or-type-name

		//

		public namespace_name (namespace_or_type_name p_namespace_or_type_name) : base ((uint) ProductionID._namespace_name_ID, (uint) production_kind.g_namespace_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_namespace_or_type_name = p_namespace_or_type_name;
		}

		public namespace_name () { }

		// Copy constructor

		public namespace_name (namespace_name p_namespace_name) : base (p_namespace_name.id, p_namespace_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_name.appInfo;
			switch ((production_kind) p_namespace_name.kind)
			{
				case production_kind.g_namespace_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_namespace_or_type_name = (p_namespace_name.m_namespace_or_type_name != null) ? new namespace_or_type_name (p_namespace_name.m_namespace_or_type_name) : null) != null) m_namespace_or_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_namespace_or_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-name

		// Content changing function(s) associated with production(s) of syntax rule namespace-name

		//
		// Content changing function associated with following production(s)
		// namespace-name -> namespace-or-type-name

		//

		public void change(namespace_or_type_name p_namespace_or_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_namespace_or_type_name = p_namespace_or_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_namespace_or_type_name != null) && m_namespace_or_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-name

		//
		// emit production tree node associated with any production of syntax rule namespace-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_namespace_name_1:
					// emit syntax tree node associated with production
					// namespace-name: namespace-or-type-name

					s += m_namespace_or_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "namespace_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_namespace_name_1:
					// emit syntax tree node associated with production
					// namespace-name: namespace-or-type-name

					s += m_namespace_or_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			namespace_name.production_kind kind = (namespace_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case namespace_name.production_kind.g_namespace_name_1:
					// traverse syntax tree node associated with production
					// namespace-name: namespace-or-type-name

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
		// initialize object associated with syntax rule namespace-name
		//

		public void _init ()
		{
			m_namespace_or_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-name

		// counter of all nodes associated with syntax rule namespace-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-name
		[DataMember (Name = "m_namespace_or_type_name")] public namespace_or_type_name m_namespace_or_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-name

		// delegate function (callback) prototype associated with syntax rule namespace-name
		public delegate bool namespace_name_Callback (SyntaxTreeCallbackReason reason, namespace_name.production_kind kind, namespace_name p_namespace_name);

		// event associated with syntax rule namespace-name
		public event namespace_name_Callback namespace_name_Event;

		// event trigger associated with syntax rule namespace-name
		public bool Raise_namespace_name_Event (SyntaxTreeCallbackReason reason, namespace_name.production_kind kind, namespace_name p_namespace_name)
		{
			bool? status = namespace_name_Event?.Invoke (reason, kind, p_namespace_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-name
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-name
		//

		public void Traverse (namespace_name p_namespace_name)
		{
			if (p_namespace_name.isLocked())
				return;
			p_namespace_name.dolock();
			namespace_name.production_kind kind = (namespace_name.production_kind) p_namespace_name.kind;
			p_namespace_name.turn_reset ();
			if (Raise_namespace_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_namespace_name))
			switch (kind)
			{
				case namespace_name.production_kind.g_namespace_name_1:
					// traverse syntax tree node associated with production
					// namespace-name: namespace-or-type-name

					if (Raise_namespace_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_name))
						Traverse (p_namespace_name.m_namespace_or_type_name);
					p_namespace_name.turn_inc ();
					Raise_namespace_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_name);
				break;
			}
			Raise_namespace_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_namespace_name);
			p_namespace_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-name
		//

		public void TraverseCommon (namespace_name p_namespace_name)
		{
			namespace_name.production_kind kind = (namespace_name.production_kind) p_namespace_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_namespace_name))
			switch (kind)
			{
				case namespace_name.production_kind.g_namespace_name_1:
					// traverse syntax tree node associated with production
					// namespace-name: namespace-or-type-name

						TraverseCommon (p_namespace_name.m_namespace_or_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_namespace_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-name

		//
		// create syntax tree node associated with production
		// namespace-name: namespace-or-type-name

		//

		public namespace_name namespace_name_1 (namespace_or_type_name p_namespace_or_type_name)
		{
			namespace_name p_namespace_name_ref = new namespace_name(p_namespace_or_type_name);
			p_namespace_or_type_name.parent = p_namespace_name_ref;
			Raise_namespace_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_name.production_kind.g_namespace_name_1, p_namespace_name_ref);
			return p_namespace_name_ref;
		}
		#endregion
	};
}
