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
	// class associated with syntax rule attribute
	//

	[DataContract]
	public class	attribute : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute
		{
			g_attribute_1 = 1,	// attribute-name attribute-arguments-optional

		};
		#endregion
		#region production markers associated with the syntax rule attribute

		// markers associated with production: attribute -> attribute-name attribute-arguments-optional

		public enum production_marker_1 : ushort
		{
			m_attribute_name,
			m_attribute_arguments_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute

		// Constructor declaration(s) associated with production(s) of syntax rule attribute

		//
		// Constructor associated with the following production(s)
		// attribute -> attribute-name attribute-arguments-optional

		//

		public attribute (attribute_name p_attribute_name, attribute_arguments_optional p_attribute_arguments_optional) : base ((uint) ProductionID._attribute_ID, (uint) production_kind.g_attribute_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_attribute_name = p_attribute_name;
			children[1] = m_attribute_arguments_optional = p_attribute_arguments_optional;
		}

		public attribute () { }

		// Copy constructor

		public attribute (attribute p_attribute) : base (p_attribute.id, p_attribute.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute.appInfo;
			switch ((production_kind) p_attribute.kind)
			{
				case production_kind.g_attribute_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_attribute_name = (p_attribute.m_attribute_name != null) ? new attribute_name (p_attribute.m_attribute_name) : null) != null) m_attribute_name.parent = this;
					if ((children [1] = m_attribute_arguments_optional = (p_attribute.m_attribute_arguments_optional != null) ? new attribute_arguments_optional (p_attribute.m_attribute_arguments_optional) : null) != null) m_attribute_arguments_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attribute_name?.Dispose ();
			m_attribute_arguments_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute

		// Content changing function(s) associated with production(s) of syntax rule attribute

		//
		// Content changing function associated with following production(s)
		// attribute -> attribute-name attribute-arguments-optional

		//

		public void change(attribute_name p_attribute_name, attribute_arguments_optional p_attribute_arguments_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_attribute_name = p_attribute_name;
			children [1] = m_attribute_arguments_optional = p_attribute_arguments_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attribute_name != null) && m_attribute_name.checkInclusion (element) ||
				(m_attribute_arguments_optional != null) && m_attribute_arguments_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute

		//
		// emit production tree node associated with any production of syntax rule attribute
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_1:
					// emit syntax tree node associated with production
					// attribute: attribute-name attribute-arguments-optional

					s += m_attribute_name.Emit (depth - 1);
					s += " ";
					s += m_attribute_arguments_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_1:
					// emit syntax tree node associated with production
					// attribute: attribute-name attribute-arguments-optional

					s += m_attribute_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_attribute_arguments_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute.production_kind kind = (attribute.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute.production_kind.g_attribute_1:
					// traverse syntax tree node associated with production
					// attribute: attribute-name attribute-arguments-optional

						m_attribute_name.Visit (visitor, appData);
						m_attribute_arguments_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attribute_name?.reparent (this);
			m_attribute_arguments_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute
		//

		public void _init ()
		{
			m_attribute_name = null;
			m_attribute_arguments_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute

		// counter of all nodes associated with syntax rule attribute
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute
		[DataMember (Name = "m_attribute_name")] public attribute_name m_attribute_name { get; private set; }
		[DataMember (Name = "m_attribute_arguments_optional")] public attribute_arguments_optional m_attribute_arguments_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute

		// delegate function (callback) prototype associated with syntax rule attribute
		public delegate bool attribute_Callback (SyntaxTreeCallbackReason reason, attribute.production_kind kind, attribute p_attribute);

		// event associated with syntax rule attribute
		public event attribute_Callback attribute_Event;

		// event trigger associated with syntax rule attribute
		public bool Raise_attribute_Event (SyntaxTreeCallbackReason reason, attribute.production_kind kind, attribute p_attribute)
		{
			bool? status = attribute_Event?.Invoke (reason, kind, p_attribute);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute
		//
		// traverse syntax tree node associated with any production of syntax rule attribute
		//

		public void Traverse (attribute p_attribute)
		{
			if (p_attribute.isLocked())
				return;
			p_attribute.dolock();
			attribute.production_kind kind = (attribute.production_kind) p_attribute.kind;
			p_attribute.turn_reset ();
			if (Raise_attribute_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute))
			switch (kind)
			{
				case attribute.production_kind.g_attribute_1:
					// traverse syntax tree node associated with production
					// attribute: attribute-name attribute-arguments-optional

					if (Raise_attribute_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute))
						Traverse (p_attribute.m_attribute_name);
					p_attribute.turn_inc ();
					if (Raise_attribute_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute))
						Traverse (p_attribute.m_attribute_arguments_optional);
					p_attribute.turn_inc ();
					Raise_attribute_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute);
				break;
			}
			Raise_attribute_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute);
			p_attribute.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute
		//

		public void TraverseCommon (attribute p_attribute)
		{
			attribute.production_kind kind = (attribute.production_kind) p_attribute.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute))
			switch (kind)
			{
				case attribute.production_kind.g_attribute_1:
					// traverse syntax tree node associated with production
					// attribute: attribute-name attribute-arguments-optional

						TraverseCommon (p_attribute.m_attribute_name);
						TraverseCommon (p_attribute.m_attribute_arguments_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute

		//
		// create syntax tree node associated with production
		// attribute: attribute-name attribute-arguments-optional

		//

		public attribute attribute_1 (attribute_name p_attribute_name, attribute_arguments_optional p_attribute_arguments_optional)
		{
			attribute p_attribute_ref = new attribute(p_attribute_name, p_attribute_arguments_optional);
			p_attribute_name.parent = p_attribute_ref;
			p_attribute_arguments_optional.parent = p_attribute_ref;
			Raise_attribute_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute.production_kind.g_attribute_1, p_attribute_ref);
			return p_attribute_ref;
		}
		#endregion
	};
}
