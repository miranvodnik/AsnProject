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
	// class associated with syntax rule attribute-name
	//

	[DataContract]
	public class	attribute_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-name
		{
			g_attribute_name_1 = 1,	// type-name

		};
		#endregion
		#region production markers associated with the syntax rule attribute-name

		// markers associated with production: attribute-name -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-name

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-name

		//
		// Constructor associated with the following production(s)
		// attribute-name -> type-name

		//

		public attribute_name (type_name p_type_name) : base ((uint) ProductionID._attribute_name_ID, (uint) production_kind.g_attribute_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		public attribute_name () { }

		// Copy constructor

		public attribute_name (attribute_name p_attribute_name) : base (p_attribute_name.id, p_attribute_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_name.appInfo;
			switch ((production_kind) p_attribute_name.kind)
			{
				case production_kind.g_attribute_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_attribute_name.m_type_name != null) ? new type_name (p_attribute_name.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-name

		// Content changing function(s) associated with production(s) of syntax rule attribute-name

		//
		// Content changing function associated with following production(s)
		// attribute-name -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-name

		//
		// emit production tree node associated with any production of syntax rule attribute-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_name_1:
					// emit syntax tree node associated with production
					// attribute-name: type-name

					s += m_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_name_1:
					// emit syntax tree node associated with production
					// attribute-name: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_name.production_kind kind = (attribute_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_name.production_kind.g_attribute_name_1:
					// traverse syntax tree node associated with production
					// attribute-name: type-name

						m_type_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-name
		//

		public void _init ()
		{
			m_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-name

		// counter of all nodes associated with syntax rule attribute-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-name
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-name

		// delegate function (callback) prototype associated with syntax rule attribute-name
		public delegate bool attribute_name_Callback (SyntaxTreeCallbackReason reason, attribute_name.production_kind kind, attribute_name p_attribute_name);

		// event associated with syntax rule attribute-name
		public event attribute_name_Callback attribute_name_Event;

		// event trigger associated with syntax rule attribute-name
		public bool Raise_attribute_name_Event (SyntaxTreeCallbackReason reason, attribute_name.production_kind kind, attribute_name p_attribute_name)
		{
			bool? status = attribute_name_Event?.Invoke (reason, kind, p_attribute_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-name
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-name
		//

		public void Traverse (attribute_name p_attribute_name)
		{
			if (p_attribute_name.isLocked())
				return;
			p_attribute_name.dolock();
			attribute_name.production_kind kind = (attribute_name.production_kind) p_attribute_name.kind;
			p_attribute_name.turn_reset ();
			if (Raise_attribute_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_name))
			switch (kind)
			{
				case attribute_name.production_kind.g_attribute_name_1:
					// traverse syntax tree node associated with production
					// attribute-name: type-name

					if (Raise_attribute_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_name))
						Traverse (p_attribute_name.m_type_name);
					p_attribute_name.turn_inc ();
					Raise_attribute_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_name);
				break;
			}
			Raise_attribute_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_name);
			p_attribute_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-name
		//

		public void TraverseCommon (attribute_name p_attribute_name)
		{
			attribute_name.production_kind kind = (attribute_name.production_kind) p_attribute_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_name))
			switch (kind)
			{
				case attribute_name.production_kind.g_attribute_name_1:
					// traverse syntax tree node associated with production
					// attribute-name: type-name

						TraverseCommon (p_attribute_name.m_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-name

		//
		// create syntax tree node associated with production
		// attribute-name: type-name

		//

		public attribute_name attribute_name_1 (type_name p_type_name)
		{
			attribute_name p_attribute_name_ref = new attribute_name(p_type_name);
			p_type_name.parent = p_attribute_name_ref;
			Raise_attribute_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_name.production_kind.g_attribute_name_1, p_attribute_name_ref);
			return p_attribute_name_ref;
		}
		#endregion
	};
}
